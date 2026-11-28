using System.Text.Json;
using PixelOffice.Core.Activity;

namespace PixelOffice.Core.ClaudeCode;

/// <summary>
/// Translates one line of a Claude Code JSONL transcript into normalized <see cref="ActivityEvent"/>s.
/// Internal line types, meta messages and malformed lines yield no events.
/// </summary>
public static class TranscriptLineParser
{
    /// <summary>Maximum length of <see cref="ActivityEvent.Summary"/>.</summary>
    public const int MaxSummaryLength = 160;

    private static readonly string[] ToolInputSummaryKeys =
        ["command", "file_path", "path", "pattern", "url", "query", "description", "skill", "prompt"];

    public static IReadOnlyList<ActivityEvent> Parse(string line, TranscriptSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return TryParseJson(line, out var document)
            ? ParseDocument(document, source)
            : [];
    }

    private static IReadOnlyList<ActivityEvent> ParseDocument(JsonDocument document, TranscriptSource source)
    {
        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || IsTrue(root, "isMeta")
                || !TryGetTimestamp(root, out var timestamp)
                || !root.TryGetProperty("message", out var message)
                || message.ValueKind != JsonValueKind.Object
                || !message.TryGetProperty("content", out var content))
            {
                return [];
            }

            var type = GetString(root, "type");
            ActivityEvent Create(ActivityEventKind kind, string text, string? tool = null) =>
                new(timestamp, source.SessionId, source.AgentId, source.ProjectKey, kind, Summarize(text), tool);

            // Text written by the developer is a prompt; text written by the model is assistant output.
            var textKind = type == "user" ? ActivityEventKind.UserPrompt : ActivityEventKind.AssistantText;
            return (type, content.ValueKind) switch
            {
                ("user", JsonValueKind.String) => [Create(ActivityEventKind.UserPrompt, content.GetString()!)],
                ("user" or "assistant", JsonValueKind.Array) => content.EnumerateArray()
                    .Select(block => ParseBlock(block, textKind, Create))
                    .OfType<ActivityEvent>()
                    .ToList(),
                _ => [],
            };
        }
    }

    private static ActivityEvent? ParseBlock(
        JsonElement block, ActivityEventKind textKind, Func<ActivityEventKind, string, string?, ActivityEvent> create) =>
        GetString(block, "type") switch
        {
            "text" => create(textKind, GetString(block, "text") ?? string.Empty, null),
            "thinking" => create(ActivityEventKind.Thinking, GetString(block, "thinking") ?? string.Empty, null),
            "tool_use" => CreateToolUse(block, create),
            "tool_result" => create(ActivityEventKind.ToolResult, DescribeToolResult(block), null),
            _ => null,
        };

    private static ActivityEvent CreateToolUse(
        JsonElement block, Func<ActivityEventKind, string, string?, ActivityEvent> create)
    {
        var tool = GetString(block, "name") ?? "tool";
        var detail = block.TryGetProperty("input", out var input) && input.ValueKind == JsonValueKind.Object
            ? ToolInputSummaryKeys.Select(key => GetString(input, key)).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))
            : null;
        return create(ActivityEventKind.ToolUse, detail is null ? tool : $"{tool}: {detail}", tool);
    }

    private static string DescribeToolResult(JsonElement block)
    {
        var text = block.TryGetProperty("content", out var content)
            ? content.ValueKind switch
            {
                JsonValueKind.String => content.GetString() ?? string.Empty,
                JsonValueKind.Array => string.Join(" ", content.EnumerateArray()
                    .Select(part => GetString(part, "text"))
                    .OfType<string>()),
                _ => string.Empty,
            }
            : string.Empty;
        return IsTrue(block, "is_error") ? $"Error: {text}" : text;
    }

    private static string Summarize(string text)
    {
        var singleLine = string.Join(" ", text.Split((char[])['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Trim())
            .Where(part => part.Length > 0));
        return singleLine.Length <= MaxSummaryLength
            ? singleLine
            : string.Concat(singleLine.AsSpan(0, MaxSummaryLength - 1), "…");
    }

    private static bool TryGetTimestamp(JsonElement root, out DateTimeOffset timestamp)
    {
        timestamp = default;
        return root.TryGetProperty("timestamp", out var value)
            && value.ValueKind == JsonValueKind.String
            && value.TryGetDateTimeOffset(out timestamp);
    }

    private static string? GetString(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(property, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static bool IsTrue(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.True;

    private static bool TryParseJson(string line, out JsonDocument document)
    {
        document = null!;
        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        try
        {
            document = JsonDocument.Parse(line);
            return true;
        }
        catch (JsonException)
        {
            // Partial or corrupt lines are expected in a live transcript; they simply yield no events.
            return false;
        }
    }
}
