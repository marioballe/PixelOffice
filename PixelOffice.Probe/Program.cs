using PixelOffice.Core.Activity;
using PixelOffice.Core.ClaudeCode;

// PixelOffice.Probe — prints today's Claude Code activity as normalized events.
// All transcript reading and interpretation lives in PixelOffice.Core (ADR-004); this is only a view.
// Usage: dotnet run --project PixelOffice.Probe [-- --claude-dir <path>]

Console.OutputEncoding = System.Text.Encoding.UTF8;
var claudeDirectory = ClaudePaths.ResolveClaudeDirectory(ReadOption(args, "--claude-dir"));
using var monitor = new ClaudeTranscriptMonitor(claudeDirectory);
using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    stop.Cancel();
};

var snapshot = monitor.TakeSnapshot();
Console.WriteLine($"PixelOffice.Probe — {claudeDirectory}");
Console.WriteLine($"Sesiones con actividad hoy: {snapshot.Count}");
foreach (var session in snapshot.OrderBy(session => session.LastEvent?.Timestamp))
{
    var last = session.LastEvent is { } lastEvent ? Format(lastEvent) : "(sin eventos)";
    Console.WriteLine($"  · {Label(session.Source.SessionId, session.Source.AgentId)} {session.Source.ProjectKey}");
    Console.WriteLine($"      último: {last}");
}

Console.WriteLine("— Eventos en directo (Ctrl+C para salir) —");
try
{
    await foreach (var activityEvent in monitor.WatchAsync(stop.Token))
    {
        Console.WriteLine(Format(activityEvent));
    }
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    Console.WriteLine("Probe detenido.");
}

static string Format(ActivityEvent activityEvent) =>
    $"{activityEvent.Timestamp.ToLocalTime():HH:mm:ss.fff} [{Label(activityEvent.SessionId, activityEvent.AgentId)}] {activityEvent.Kind}: {activityEvent.Summary}";

static string Label(string sessionId, string? agentId) =>
    agentId is null ? Short(sessionId) : $"{Short(sessionId)}/{agentId}";

static string Short(string id) => id.Length > 8 ? id[..8] : id;

static string? ReadOption(string[] arguments, string name) =>
    arguments.SkipWhile(argument => argument != name).Skip(1).FirstOrDefault();
