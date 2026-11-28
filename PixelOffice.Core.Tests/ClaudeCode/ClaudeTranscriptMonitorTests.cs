using System.Security.Cryptography;
using System.Text;
using PixelOffice.Core.Activity;
using PixelOffice.Core.ClaudeCode;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace PixelOffice.Core.Tests.ClaudeCode;

public sealed class ClaudeTranscriptMonitorTests : IDisposable
{
    private static readonly TimeSpan LiveBudget = TimeSpan.FromSeconds(2);

    private readonly string _claudeDir = Directory.CreateTempSubdirectory("pixeloffice-claude-").FullName;

    public void Dispose() => Directory.Delete(_claudeDir, recursive: true);

    private string ProjectsDir => Path.Combine(_claudeDir, "projects");

    private static string TextLine(string text, DateTimeOffset at) =>
        $$$"""{"type":"assistant","timestamp":"{{{at.UtcDateTime:O}}}","message":{"content":[{"type":"text","text":"{{{text}}}"}]}}""" + "\n";

    private static string ToolUseLine(string command, DateTimeOffset at) =>
        $$$"""{"type":"assistant","timestamp":"{{{at.UtcDateTime:O}}}","message":{"content":[{"type":"tool_use","id":"t1","name":"Bash","input":{"command":"{{{command}}}"}}]}}""" + "\n";

    private string WriteTranscript(string relativePath, string content, DateTime? lastWrite = null)
    {
        var path = Path.Combine(ProjectsDir, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, new UTF8Encoding(false));
        if (lastWrite is { } when)
        {
            File.SetLastWriteTime(path, when);
        }

        return path;
    }

    private static void Append(string path, string text)
    {
        using var writer = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        writer.Write(Encoding.UTF8.GetBytes(text));
    }

    private static async Task<ActivityEvent> NextEventAsync(IAsyncEnumerator<ActivityEvent> events)
    {
        Assert.True(await events.MoveNextAsync(), "The event stream ended unexpectedly.");
        return events.Current;
    }

    // claude-code-data-sources-01-AC-2
    [Fact]
    public void TakeSnapshot_ShouldListTodaysMainAndSubagentTranscripts_AndSkipOlderOnes()
    {
        var now = DateTimeOffset.Now;
        WriteTranscript(@"C--git-demo\today-session.jsonl", TextLine("primero", now) + ToolUseLine("dotnet build", now));
        WriteTranscript(@"C--git-demo\today-session\subagents\agent-a1.jsonl", TextLine("sub", now));
        WriteTranscript(@"C--git-demo\today-session\subagents\agent-a1.meta.json", "{}");
        WriteTranscript(@"C--git-demo\today-session\tool-results\x.txt", "ruido");
        WriteTranscript(@"C--git-other\old-session.jsonl", TextLine("viejo", now.AddDays(-1)), DateTime.Now.AddDays(-1));
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);

        var snapshot = monitor.TakeSnapshot();

        Assert.Equal(2, snapshot.Count);
        var main = Assert.Single(snapshot, s => s.Source.AgentId is null);
        Assert.Equal(new TranscriptSource("C--git-demo", "today-session", null), main.Source);
        Assert.Equal("Bash: dotnet build", main.LastEvent?.Summary);
        var sub = Assert.Single(snapshot, s => s.Source.AgentId is not null);
        Assert.Equal(new TranscriptSource("C--git-demo", "today-session", "agent-a1"), sub.Source);
        Assert.Equal("sub", sub.LastEvent?.Summary);
        Assert.DoesNotContain(snapshot, s => s.Source.SessionId == "old-session");
    }

    [Fact]
    public void TakeSnapshot_ShouldReturnEmpty_WhenProjectsFolderDoesNotExist()
    {
        using var monitor = new ClaudeTranscriptMonitor(Path.Combine(_claudeDir, "nope"));

        Assert.Empty(monitor.TakeSnapshot());
    }

    // claude-code-data-sources-01-AC-1
    [Fact]
    public async Task WatchAsync_ShouldEmitAppendedEvent_WithinTwoSeconds()
    {
        var path = WriteTranscript(@"C--git-demo\s1.jsonl", TextLine("inicio", DateTimeOffset.Now));
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);
        monitor.TakeSnapshot();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var events = monitor.WatchAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        var pending = NextEventAsync(events);
        await Task.Delay(200, cts.Token);

        var clock = Stopwatch.StartNew();
        Append(path, ToolUseLine("dotnet test", DateTimeOffset.Now));
        var received = await pending;
        clock.Stop();

        Assert.Equal(ActivityEventKind.ToolUse, received.Kind);
        Assert.Equal("Bash: dotnet test", received.Summary);
        Assert.Equal("s1", received.SessionId);
        Assert.True(clock.Elapsed <= LiveBudget, $"Event took {clock.ElapsedMilliseconds} ms.");
    }

    // claude-code-data-sources-01-AC-1
    [Fact]
    public async Task WatchAsync_ShouldEmitEventsOfSessionCreatedAfterStart_WithinTwoSeconds()
    {
        Directory.CreateDirectory(ProjectsDir);
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);
        monitor.TakeSnapshot();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var events = monitor.WatchAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        var pending = NextEventAsync(events);
        await Task.Delay(200, cts.Token);

        var clock = Stopwatch.StartNew();
        WriteTranscript(@"C--git-new\fresh.jsonl", TextLine("hola", DateTimeOffset.Now));
        var received = await pending;
        clock.Stop();

        Assert.Equal("fresh", received.SessionId);
        Assert.Equal("hola", received.Summary);
        Assert.True(clock.Elapsed <= LiveBudget, $"Event took {clock.ElapsedMilliseconds} ms.");
    }

    // claude-code-data-sources-01-AC-2
    [Fact]
    public async Task WatchAsync_ShouldNotReplayOldEvents_WhenOldSessionIsResumedToday()
    {
        var past = DateTimeOffset.Now.AddDays(-2);
        var path = WriteTranscript(@"C--git-demo\resumed.jsonl", TextLine("antiguo", past), DateTime.Now.AddDays(-2));
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);
        Assert.Empty(monitor.TakeSnapshot());
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var events = monitor.WatchAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        var pending = NextEventAsync(events);
        await Task.Delay(200, cts.Token);

        Append(path, TextLine("retomado", DateTimeOffset.Now));

        Assert.Equal("retomado", (await pending).Summary);
    }

    // claude-code-data-sources-01-AC-3
    [Fact]
    public async Task SnapshotAndWatch_ShouldNotModifyAnyFileUnderClaudeDirectory()
    {
        var now = DateTimeOffset.Now;
        WriteTranscript(@"C--git-demo\s1.jsonl", TextLine("a", now));
        WriteTranscript(@"C--git-demo\s1\subagents\agent-b.jsonl", TextLine("b", now));
        WriteTranscript(@"C--git-demo\s0.jsonl", TextLine("c", now.AddDays(-1)), DateTime.Now.AddDays(-1));
        var before = Fingerprint();
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);

        monitor.TakeSnapshot();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1.5));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in monitor.WatchAsync(cts.Token))
            {
            }
        });

        Assert.Equal(before, Fingerprint());
    }

    private Dictionary<string, string> Fingerprint() =>
        Directory.EnumerateFiles(_claudeDir, "*", SearchOption.AllDirectories).ToDictionary(
            path => path,
            path => $"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))}|{File.GetLastWriteTimeUtc(path):O}");

    // claude-code-data-sources-01-AC-1
    [Fact]
    public async Task WatchAsync_ShouldFallBackToPolling_WhenProjectsFolderAppearsAfterStart()
    {
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);
        Assert.Empty(monitor.TakeSnapshot());
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var events = monitor.WatchAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        var pending = NextEventAsync(events);
        await Task.Delay(200, cts.Token);

        var clock = Stopwatch.StartNew();
        WriteTranscript(@"C--git-late\late.jsonl", TextLine("tarde", DateTimeOffset.Now));
        var received = await pending;
        clock.Stop();

        Assert.Equal("tarde", received.Summary);
        Assert.True(clock.Elapsed <= LiveBudget, $"Event took {clock.ElapsedMilliseconds} ms.");
    }

    // claude-code-data-sources-01-AC-3
    [Fact]
    public async Task WatchAsync_ShouldKeepGoing_WhenTranscriptIsTemporarilyLockedExclusively()
    {
        var path = WriteTranscript(@"C--git-demo\locked.jsonl", TextLine("inicio", DateTimeOffset.Now));
        using var monitor = new ClaudeTranscriptMonitor(_claudeDir);
        monitor.TakeSnapshot();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var events = monitor.WatchAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        var pending = NextEventAsync(events);

        using (var exclusive = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.None))
        {
            exclusive.Write(Encoding.UTF8.GetBytes(TextLine("bloqueado", DateTimeOffset.Now)));
            exclusive.Flush();
            await Task.Delay(1200, cts.Token);
            Assert.False(pending.IsCompleted);
        }

        Assert.Equal("bloqueado", (await pending).Summary);
    }

    [Fact]
    public void ResolveClaudeDirectory_ShouldUseEnvironmentVariable_WhenNoExplicitPath()
    {
        var previous = Environment.GetEnvironmentVariable(ClaudePaths.ConfigDirEnvironmentVariable);
        try
        {
            Environment.SetEnvironmentVariable(ClaudePaths.ConfigDirEnvironmentVariable, @"E:\from-env");

            Assert.Equal(@"E:\from-env", ClaudePaths.ResolveClaudeDirectory(""));
        }
        finally
        {
            Environment.SetEnvironmentVariable(ClaudePaths.ConfigDirEnvironmentVariable, previous);
        }
    }

    [Fact]
    public void ResolveClaudeDirectory_ShouldPreferExplicitPath()
    {
        Assert.Equal(@"D:\custom", ClaudePaths.ResolveClaudeDirectory(@"D:\custom"));
    }

    [Fact]
    public void ResolveClaudeDirectory_ShouldFallBackToUserProfile_WhenNoOverrideOrEnvironment()
    {
        var expected = Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR") is { Length: > 0 } env
            ? env
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");

        Assert.Equal(expected, ClaudePaths.ResolveClaudeDirectory(null));
    }
}
