namespace PixelOffice.Core.ClaudeCode;

/// <summary>Locates Claude Code's local configuration directory.</summary>
public static class ClaudePaths
{
    /// <summary>Environment variable Claude Code honours to relocate its configuration directory.</summary>
    public const string ConfigDirEnvironmentVariable = "CLAUDE_CONFIG_DIR";

    /// <summary>
    /// Returns <paramref name="explicitDirectory"/> when given, else <c>CLAUDE_CONFIG_DIR</c> when set,
    /// else <c>%USERPROFILE%\.claude</c>.
    /// </summary>
    public static string ResolveClaudeDirectory(string? explicitDirectory) =>
        explicitDirectory is { Length: > 0 }
            ? explicitDirectory
            : Environment.GetEnvironmentVariable(ConfigDirEnvironmentVariable) is { Length: > 0 } fromEnvironment
                ? fromEnvironment
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");
}
