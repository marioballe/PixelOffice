using System.Text;
using PixelOffice.Core.ClaudeCode;

namespace PixelOffice.Core.Tests.ClaudeCode;

public sealed class TranscriptTailTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("pixeloffice-tail-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private string NewFile(string content = "")
    {
        var path = Path.Combine(_dir, $"{Guid.NewGuid():N}.jsonl");
        File.WriteAllText(path, content, new UTF8Encoding(false));
        return path;
    }

    private static void Append(string path, string text)
    {
        using var writer = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        var bytes = Encoding.UTF8.GetBytes(text);
        writer.Write(bytes);
    }

    [Fact]
    public void ReadNewLines_ShouldReturnOnlyLinesAppendedSinceLastRead()
    {
        var path = NewFile("uno\ndos\n");
        var tail = new TranscriptTail(path);

        Assert.Equal(["uno", "dos"], tail.ReadNewLines());
        Assert.Empty(tail.ReadNewLines());

        Append(path, "tres\r\n");

        Assert.Equal(["tres"], tail.ReadNewLines());
    }

    // claude-code-data-sources-01-AC-3
    [Fact]
    public void ReadNewLines_ShouldHoldBackPartialLine_UntilItIsCompleted()
    {
        var path = NewFile("{\"a\":");
        var tail = new TranscriptTail(path);

        Assert.Empty(tail.ReadNewLines());

        Append(path, "1}\n");

        Assert.Equal(["{\"a\":1}"], tail.ReadNewLines());
    }

    [Fact]
    public void ReadNewLines_ShouldKeepMultiByteCharactersIntact()
    {
        var path = NewFile("¿Qué tal? ñandú 🐢\n");

        Assert.Equal(["¿Qué tal? ñandú 🐢"], new TranscriptTail(path).ReadNewLines());
    }

    [Fact]
    public void ReadNewLines_ShouldRestartFromBeginning_WhenFileIsTruncated()
    {
        var path = NewFile("uno\ndos\n");
        var tail = new TranscriptTail(path);
        tail.ReadNewLines();

        File.WriteAllText(path, "nuevo\n");

        Assert.Equal(["nuevo"], tail.ReadNewLines());
    }

    [Fact]
    public void ReadNewLines_ShouldReturnEmpty_WhenFileDoesNotExist()
    {
        Assert.Empty(new TranscriptTail(Path.Combine(_dir, "missing.jsonl")).ReadNewLines());
    }

    // claude-code-data-sources-01-AC-3
    [Fact]
    public void ReadNewLines_ShouldWork_WhileWriterHoldsTheFileOpen()
    {
        var path = NewFile();
        var tail = new TranscriptTail(path);
        using var writer = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);

        writer.Write(Encoding.UTF8.GetBytes("linea\n"));
        writer.Flush();

        Assert.Equal(["linea"], tail.ReadNewLines());
    }

    // claude-code-data-sources-01-AC-3
    [Fact]
    public void OpenForSharedRead_ShouldNotBlockWritersAppendersOrDeleters()
    {
        var path = NewFile("uno\n");

        using (TranscriptTail.OpenForSharedRead(path))
        {
            // A writer that only shares reads (strictest common case) must still be able to open the file.
            using (var writer = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read))
            {
                writer.Write(Encoding.UTF8.GetBytes("dos\n"));
            }

            var renamed = path + ".old";
            File.Move(path, renamed);
            File.Delete(renamed);
        }

        Assert.False(File.Exists(path));
    }
}
