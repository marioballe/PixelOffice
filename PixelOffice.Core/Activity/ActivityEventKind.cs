namespace PixelOffice.Core.Activity;

/// <summary>Kind of observable thing an agent did.</summary>
public enum ActivityEventKind
{
    /// <summary>The developer sent a prompt to the agent.</summary>
    UserPrompt,

    /// <summary>The agent wrote visible text.</summary>
    AssistantText,

    /// <summary>The agent reasoned before acting.</summary>
    Thinking,

    /// <summary>The agent invoked a tool.</summary>
    ToolUse,

    /// <summary>A tool returned its result to the agent.</summary>
    ToolResult,
}
