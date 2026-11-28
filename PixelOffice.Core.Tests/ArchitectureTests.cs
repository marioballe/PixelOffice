using PixelOffice.Core.ClaudeCode;

namespace PixelOffice.Core.Tests;

public class ArchitectureTests
{
    private static readonly string[] ForbiddenInProbe =
        ["System.Text.Json", "JsonDocument", "JsonSerializer", "JsonElement", "StreamReader", "FileStream", "File.Read"];

    // claude-code-data-sources-01-AC-4
    [Fact]
    public void Core_ShouldNotReferenceProbe()
    {
        var referenced = typeof(TranscriptLineParser).Assembly.GetReferencedAssemblies().Select(name => name.Name);

        Assert.DoesNotContain("PixelOffice.Probe", referenced);
    }

    // claude-code-data-sources-01-AC-4
    [Fact]
    public void Probe_ShouldContainNoTranscriptReadingOrParsingLogic()
    {
        var probeDirectory = Path.Combine(RepositoryRoot.Find(), "PixelOffice.Probe");
        var sources = Directory.EnumerateFiles(probeDirectory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .ToList();

        Assert.NotEmpty(sources);
        var offenders = sources
            .SelectMany(path => ForbiddenInProbe
                .Where(File.ReadAllText(path).Contains)
                .Select(token => $"{Path.GetFileName(path)} uses {token}"))
            .ToList();
        Assert.Empty(offenders);
    }

    // claude-code-data-sources-01-AC-4
    [Fact]
    public void Probe_ShouldDependOnCoreForTranscriptAccess()
    {
        var project = File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "PixelOffice.Probe", "PixelOffice.Probe.csproj"));

        Assert.Contains(@"..\PixelOffice.Core\PixelOffice.Core.csproj", project);
    }
}
