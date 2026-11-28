namespace PixelOffice.Core.Activity;

/// <summary>
/// Provider-agnostic activity event. Every PixelOffice module consumes this type and never the
/// source format (see ADR-004).
/// </summary>
/// <param name="Timestamp">When the source recorded the event.</param>
/// <param name="SessionId">Session (agent) the event belongs to.</param>
/// <param name="AgentId">Subagent id when the event comes from a subagent; <c>null</c> for the main agent.</param>
/// <param name="ProjectKey">Project the session works on, as named by the source.</param>
/// <param name="Kind">What happened.</param>
/// <param name="Summary">One-line, length-capped human summary.</param>
/// <param name="ToolName">Tool involved, for <see cref="ActivityEventKind.ToolUse"/> events.</param>
public sealed record ActivityEvent(
    DateTimeOffset Timestamp,
    string SessionId,
    string? AgentId,
    string ProjectKey,
    ActivityEventKind Kind,
    string Summary,
    string? ToolName = null);
