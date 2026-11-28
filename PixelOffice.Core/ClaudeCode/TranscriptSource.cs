namespace PixelOffice.Core.ClaudeCode;

/// <summary>Identity of a Claude Code transcript file: whose events it holds.</summary>
/// <param name="ProjectKey">Folder name under <c>projects/</c> (Claude Code's encoded project path).</param>
/// <param name="SessionId">Session id (main transcript file name, or parent folder for subagents).</param>
/// <param name="AgentId">Subagent id for <c>subagents/agent-*.jsonl</c> files; <c>null</c> for main transcripts.</param>
public sealed record TranscriptSource(string ProjectKey, string SessionId, string? AgentId);
