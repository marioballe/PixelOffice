using System.Runtime.CompilerServices;
using System.Threading.Channels;
using PixelOffice.Core.Activity;

namespace PixelOffice.Core.ClaudeCode;

/// <summary>
/// Follows today's Claude Code transcripts (main sessions and subagents) under
/// <c>&lt;claude dir&gt;/projects</c> and turns new lines into <see cref="ActivityEvent"/>s.
/// Read-only by design (ADR-003): files are only ever opened for shared reading.
/// </summary>
/// <remarks>
/// Call <see cref="TakeSnapshot"/> once, then enumerate <see cref="WatchAsync"/>. Change notifications
/// come from a <see cref="FileSystemWatcher"/>; a polling pass every <c>pollInterval</c> covers
/// notifications Windows drops or coalesces, so an appended line surfaces within one interval.
/// </remarks>
public sealed class ClaudeTranscriptMonitor : IDisposable
{
    private const string SubagentsFolder = "subagents";
    private const string SubagentFilePattern = "agent-*.jsonl";
    private const string TranscriptFilePattern = "*.jsonl";

    private readonly string _projectsDirectory;
    private readonly TimeSpan _pollInterval;
    private readonly TimeProvider _timeProvider;
    private readonly Dictionary<string, TrackedTranscript> _tracked = new(StringComparer.OrdinalIgnoreCase);
    private readonly Channel<bool> _changeSignal =
        Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    private DateTimeOffset _startedAt;
    private FileSystemWatcher? _watcher;

    public ClaudeTranscriptMonitor(string claudeDirectory, TimeSpan? pollInterval = null, TimeProvider? timeProvider = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(claudeDirectory);
        _projectsDirectory = Path.Combine(claudeDirectory, "projects");
        _pollInterval = pollInterval ?? TimeSpan.FromMilliseconds(500);
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>
    /// Discovers every transcript modified today, reads it fully once and returns its latest event.
    /// From then on only new lines are read.
    /// </summary>
    public IReadOnlyList<SessionSnapshot> TakeSnapshot()
    {
        _startedAt = _timeProvider.GetLocalNow();
        var tracked = DiscoverTodaysTranscripts()
            .Select(found => new TrackedTranscript(new TranscriptTail(found.Path), found.Source, NotBefore: null))
            .ToList();
        foreach (var transcript in tracked)
        {
            _tracked[transcript.Tail.Path] = transcript;
        }

        return tracked
            .Select(transcript => new SessionSnapshot(transcript.Source, ReadNewEvents(transcript).LastOrDefault()))
            .ToList();
    }

    /// <summary>Streams events appended after <see cref="TakeSnapshot"/>, including from sessions that start later.</summary>
    public async IAsyncEnumerable<ActivityEvent> WatchAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // No-op once running; retried each pass so a projects folder created later still gets watched.
            StartWatcher();
            foreach (var activityEvent in Scan())
            {
                yield return activityEvent;
            }

            await WaitForChangeOrPollAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public void Dispose()
    {
        _watcher?.Dispose();
        _changeSignal.Writer.TryComplete();
    }

    private IReadOnlyList<ActivityEvent> Scan()
    {
        // Sessions that appear (or are resumed) after the snapshot only contribute events from then on.
        foreach (var found in DiscoverTodaysTranscripts().Where(found => !_tracked.ContainsKey(found.Path)))
        {
            Track(found.Path, found.Source, notBefore: _startedAt);
        }

        return _tracked.Values
            .SelectMany(ReadNewEvents)
            .OrderBy(activityEvent => activityEvent.Timestamp)
            .ToList();
    }

    private void Track(string path, TranscriptSource source, DateTimeOffset? notBefore) =>
        _tracked[path] = new TrackedTranscript(new TranscriptTail(path), source, notBefore);

    private static IEnumerable<ActivityEvent> ReadNewEvents(TrackedTranscript tracked) =>
        TryReadNewLines(tracked.Tail)
            .SelectMany(line => TranscriptLineParser.Parse(line, tracked.Source))
            .Where(activityEvent => tracked.NotBefore is not { } notBefore || activityEvent.Timestamp >= notBefore);

    private static IReadOnlyList<string> TryReadNewLines(TranscriptTail tail)
    {
        try
        {
            return tail.ReadNewLines();
        }
        catch (IOException)
        {
            // The file vanished or is mid-rotation; the next pass retries from the same offset.
            return [];
        }
    }

    private IEnumerable<(string Path, TranscriptSource Source)> DiscoverTodaysTranscripts()
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        return EnumerateTranscripts()
            .Where(found => DateOnly.FromDateTime(File.GetLastWriteTime(found.Path)) == today)
            .ToList();
    }

    private IEnumerable<(string Path, TranscriptSource Source)> EnumerateTranscripts()
    {
        if (!Directory.Exists(_projectsDirectory))
        {
            return [];
        }

        try
        {
            return Directory.EnumerateDirectories(_projectsDirectory)
                .SelectMany(EnumerateProjectTranscripts)
                .ToList();
        }
        catch (IOException)
        {
            // A folder disappeared while enumerating; the next pass sees a consistent tree.
            return [];
        }
    }

    private static IEnumerable<(string Path, TranscriptSource Source)> EnumerateProjectTranscripts(string projectDirectory)
    {
        var projectKey = Path.GetFileName(projectDirectory);
        var mainTranscripts = Directory.EnumerateFiles(projectDirectory, TranscriptFilePattern)
            .Select(path => (path, new TranscriptSource(projectKey, Path.GetFileNameWithoutExtension(path), AgentId: null)));
        var subagentTranscripts = Directory.EnumerateDirectories(projectDirectory)
            .Select(sessionDirectory => (sessionDirectory, subagents: Path.Combine(sessionDirectory, SubagentsFolder)))
            .Where(pair => Directory.Exists(pair.subagents))
            .SelectMany(pair => Directory.EnumerateFiles(pair.subagents, SubagentFilePattern)
                .Select(path => (path, new TranscriptSource(
                    projectKey,
                    Path.GetFileName(pair.sessionDirectory),
                    Path.GetFileNameWithoutExtension(path)))));
        return mainTranscripts.Concat(subagentTranscripts);
    }

    private void StartWatcher()
    {
        if (_watcher is not null || !Directory.Exists(_projectsDirectory))
        {
            return;
        }

        _watcher = new FileSystemWatcher(_projectsDirectory, TranscriptFilePattern)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
            InternalBufferSize = 64 * 1024,
        };
        _watcher.Changed += (_, _) => SignalChange();
        _watcher.Created += (_, _) => SignalChange();
        _watcher.Renamed += (_, _) => SignalChange();
        _watcher.Error += (_, _) => SignalChange();
        _watcher.EnableRaisingEvents = true;
    }

    private void SignalChange() => _changeSignal.Writer.TryWrite(true);

    private async Task WaitForChangeOrPollAsync(CancellationToken cancellationToken)
    {
        var changed = _changeSignal.Reader.WaitToReadAsync(cancellationToken).AsTask();
        var poll = Task.Delay(_pollInterval, _timeProvider, cancellationToken);
        await Task.WhenAny(changed, poll).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        _changeSignal.Reader.TryRead(out _);
    }

    private sealed record TrackedTranscript(TranscriptTail Tail, TranscriptSource Source, DateTimeOffset? NotBefore);
}
