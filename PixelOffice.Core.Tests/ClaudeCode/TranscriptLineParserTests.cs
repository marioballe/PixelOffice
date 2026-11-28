using PixelOffice.Core.Activity;
using PixelOffice.Core.ClaudeCode;

namespace PixelOffice.Core.Tests.ClaudeCode;

public class TranscriptLineParserTests
{
    private static readonly TranscriptSource Source = new("C--git-demo", "sess-1", AgentId: null);

    private const string Ts = "2026-11-28T11:55:54.311Z";

    // claude-code-data-sources-01-AC-1
    [Fact]
    public void ShouldEmitUserPrompt_WhenUserLineHasStringContent()
    {
        var line = $$$"""{"type":"user","timestamp":"{{{Ts}}}","sessionId":"sess-1","message":{"role":"user","content":"Arregla el build\nporfa"}}""";

        var events = TranscriptLineParser.Parse(line, Source);

        var e = Assert.Single(events);
        Assert.Equal(ActivityEventKind.UserPrompt, e.Kind);
        Assert.Equal("Arregla el build porfa", e.Summary);
        Assert.Equal("sess-1", e.SessionId);
        Assert.Equal("C--git-demo", e.ProjectKey);
        Assert.Null(e.AgentId);
        Assert.Equal(DateTimeOffset.Parse(Ts), e.Timestamp);
    }

    // claude-code-data-sources-01-AC-1
    [Fact]
    public void ShouldEmitOneEventPerBlock_WhenAssistantLineHasTextThinkingAndToolUse()
    {
        var line = $$$"""
            {"type":"assistant","timestamp":"{{{Ts}}}","sessionId":"sess-1","message":{"role":"assistant","model":"claude-opus-5-5","content":[
              {"type":"thinking","thinking":"Voy a mirar el csproj"},
              {"type":"text","text":"Reviso el proyecto."},
              {"type":"tool_use","id":"toolu_1","name":"Bash","input":{"command":"dotnet build","description":"Build solution"}}
            ]}}
            """.ReplaceLineEndings("");

        var events = TranscriptLineParser.Parse(line, Source);

        Assert.Collection(events,
            e => { Assert.Equal(ActivityEventKind.Thinking, e.Kind); Assert.Equal("Voy a mirar el csproj", e.Summary); },
            e => { Assert.Equal(ActivityEventKind.AssistantText, e.Kind); Assert.Equal("Reviso el proyecto.", e.Summary); },
            e =>
            {
                Assert.Equal(ActivityEventKind.ToolUse, e.Kind);
                Assert.Equal("Bash", e.ToolName);
                Assert.Equal("Bash: dotnet build", e.Summary);
            });
    }

    // claude-code-data-sources-01-AC-1
    [Theory]
    [InlineData("""{"file_path":"C:\\src\\Program.cs","old_string":"a","new_string":"b"}""", "Edit", "Edit: C:\\src\\Program.cs")]
    [InlineData("""{"pattern":"**/*.cs"}""", "Glob", "Glob: **/*.cs")]
    [InlineData("""{"description":"Explorar el repo","prompt":"..."}""", "Agent", "Agent: Explorar el repo")]
    [InlineData("""{"other":1}""", "Mystery", "Mystery")]
    public void ShouldSummarizeToolUseWithMostRelevantInput(string input, string tool, string expected)
    {
        var line = $$$"""{"type":"assistant","timestamp":"{{{Ts}}}","message":{"content":[{"type":"tool_use","id":"t","name":"{{{tool}}}","input":{{{input}}}}]}}""";

        var e = Assert.Single(TranscriptLineParser.Parse(line, Source));

        Assert.Equal(expected, e.Summary);
    }

    // claude-code-data-sources-01-AC-1
    [Fact]
    public void ShouldEmitToolResult_WhenUserLineCarriesToolResultBlocks()
    {
        var line = $$$"""{"type":"user","timestamp":"{{{Ts}}}","message":{"role":"user","content":[{"type":"tool_use_id","x":1},{"type":"tool_result","tool_use_id":"toolu_1","is_error":true,"content":[{"type":"text","text":"Exit code 1\nerror CS1002"}]}]}}""";

        var e = Assert.Single(TranscriptLineParser.Parse(line, Source));

        Assert.Equal(ActivityEventKind.ToolResult, e.Kind);
        Assert.Equal("Error: Exit code 1 error CS1002", e.Summary);
    }

    [Fact]
    public void ShouldUseStringToolResultContent()
    {
        var line = $$$"""{"type":"user","timestamp":"{{{Ts}}}","message":{"content":[{"type":"tool_result","tool_use_id":"t","content":"ok"}]}}""";

        var e = Assert.Single(TranscriptLineParser.Parse(line, Source));

        Assert.Equal("ok", e.Summary);
    }

    [Theory]
    [InlineData("""{"type":"api-request","id":"x"}""")]
    [InlineData("""{"type":"mode","mode":"normal","sessionId":"s"}""")]
    [InlineData("""{"type":"attachment","timestamp":"2026-11-28T11:55:54.311Z"}""")]
    [InlineData("""{"type":"user","isMeta":true,"timestamp":"2026-11-28T11:55:54.311Z","message":{"content":"skill body"}}""")]
    [InlineData("""{"type":"assistant"}""")]
    [InlineData("not json at all")]
    [InlineData("""{"type":"user","timestamp":"2026-11""")]
    [InlineData("")]
    public void ShouldIgnoreInternalMetaAndMalformedLines(string line)
    {
        Assert.Empty(TranscriptLineParser.Parse(line, Source));
    }

    [Theory]
    [InlineData("""[1,2]""")]
    [InlineData("""{"type":"user","timestamp":"2026-11-28T11:55:54.311Z"}""")]
    [InlineData("""{"type":"user","timestamp":"2026-11-28T11:55:54.311Z","message":{"role":"user"}}""")]
    [InlineData("""{"type":"user","timestamp":"2026-11-28T11:55:54.311Z","message":{"content":{"weird":true}}}""")]
    [InlineData("""{"type":"assistant","timestamp":"2026-11-28T11:55:54.311Z","message":{"content":"plain string"}}""")]
    [InlineData("""{"type":"user","timestamp":12345,"message":{"content":"x"}}""")]
    [InlineData("""{"type":"user","timestamp":"2026-11-28T11:55:54.311Z","message":"not-an-object"}""")]
    [InlineData("""{"type":"assistant","timestamp":"2026-11-28T11:55:54.311Z","message":{"content":[{"type":"image"},"not-an-object"]}}""")]
    public void ShouldIgnoreLinesWithUnexpectedShapes(string line)
    {
        Assert.Empty(TranscriptLineParser.Parse(line, Source));
    }

    // claude-code-data-sources-01-AC-1
    [Fact]
    public void ShouldEmitUserPrompt_WhenUserLineHasTextBlocks()
    {
        var line = $$$"""{"type":"user","timestamp":"{{{Ts}}}","message":{"role":"user","content":[{"type":"text","text":"Revisa el PR"}]}}""";

        var e = Assert.Single(TranscriptLineParser.Parse(line, Source));

        Assert.Equal((ActivityEventKind.UserPrompt, "Revisa el PR"), (e.Kind, e.Summary));
    }

    [Fact]
    public void ShouldTolerateMissingBlockFields()
    {
        var line = $$$"""{"type":"assistant","timestamp":"{{{Ts}}}","message":{"content":[{"type":"text"},{"type":"thinking"},{"type":"tool_use","input":"not-an-object"},{"type":"tool_result","content":42},{"type":"tool_result"}]}}""";

        var events = TranscriptLineParser.Parse(line, Source);

        Assert.Collection(events,
            e => Assert.Equal((ActivityEventKind.AssistantText, ""), (e.Kind, e.Summary)),
            e => Assert.Equal((ActivityEventKind.Thinking, ""), (e.Kind, e.Summary)),
            e => Assert.Equal((ActivityEventKind.ToolUse, "tool", "tool"), (e.Kind, e.Summary, e.ToolName)),
            e => Assert.Equal((ActivityEventKind.ToolResult, ""), (e.Kind, e.Summary)),
            e => Assert.Equal((ActivityEventKind.ToolResult, ""), (e.Kind, e.Summary)));
    }

    [Fact]
    public void ShouldTruncateLongSummariesToSingleLine()
    {
        var longText = string.Join("\n", Enumerable.Repeat("palabra", 100));
        var line = $$$"""{"type":"assistant","timestamp":"{{{Ts}}}","message":{"content":[{"type":"text","text":"{{{longText.Replace("\n", "\\n")}}}"}]}}""";

        var e = Assert.Single(TranscriptLineParser.Parse(line, Source));

        Assert.True(e.Summary.Length <= TranscriptLineParser.MaxSummaryLength);
        Assert.DoesNotContain('\n', e.Summary);
        Assert.EndsWith("…", e.Summary);
    }

    [Fact]
    public void ShouldCarryAgentId_WhenSourceIsSubagentTranscript()
    {
        var sub = new TranscriptSource("C--git-demo", "sess-1", AgentId: "agent-abc");
        var line = $$$"""{"type":"assistant","timestamp":"{{{Ts}}}","isSidechain":true,"message":{"content":[{"type":"text","text":"hola"}]}}""";

        var e = Assert.Single(TranscriptLineParser.Parse(line, sub));

        Assert.Equal("agent-abc", e.AgentId);
        Assert.Equal("sess-1", e.SessionId);
    }
}
