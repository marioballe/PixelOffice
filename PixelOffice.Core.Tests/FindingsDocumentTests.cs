namespace PixelOffice.Core.Tests;

public class FindingsDocumentTests
{
    private static string ReadFindings() =>
        File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "docs", "findings", "claude-code-data-sources.md"));

    private static string Section(string document, string heading)
    {
        var start = document.IndexOf($"## {heading}", StringComparison.Ordinal);
        Assert.True(start >= 0, $"Missing section '## {heading}'.");
        var next = document.IndexOf("\n## ", start + 3, StringComparison.Ordinal);
        return next < 0 ? document[start..] : document[start..next];
    }

    // claude-code-data-sources-01-AC-5
    [Fact]
    public void FindingsDocument_ShouldDescribeTranscriptFormat_WithExamples()
    {
        var section = Section(ReadFindings(), "Formato de las transcripciones JSONL");

        Assert.All(
            ["Tipos de línea", "tool_use", "tool_result", "message.model", "message.usage", "Ejemplos anonimizados", "```json"],
            expected => Assert.Contains(expected, section));
    }

    // claude-code-data-sources-01-AC-5
    [Fact]
    public void FindingsDocument_ShouldDescribeLiveTracking_WithMeasuredLatencyAndLockAvoidance()
    {
        var section = Section(ReadFindings(), "Seguimiento en directo en Windows");

        Assert.All(
            ["Estrategia elegida", "Cómo se evita el bloqueo", "FileShare.ReadWrite", "Latencia medida"],
            expected => Assert.Contains(expected, section));
        Assert.Matches(@"\d+ ms", section);
    }
}
