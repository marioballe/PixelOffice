using System.Text;

namespace PixelOffice.Core.ClaudeCode;

/// <summary>
/// Incremental, read-only reader of an append-only JSONL file. Each call returns the complete lines
/// appended since the previous call; a trailing partial line is held back until its newline arrives.
/// The file is opened only for the duration of a read and shared for read, write and delete, so the
/// writer (Claude Code) is never blocked (see ADR-003).
/// </summary>
public sealed class TranscriptTail
{
    private long _offset;

    public TranscriptTail(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Path = path;
    }

    public string Path { get; }

    /// <summary>Opens <paramref name="path"/> for reading without denying any access to other processes.</summary>
    public static FileStream OpenForSharedRead(string path) =>
        new(path, new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.ReadWrite | FileShare.Delete,
            Options = FileOptions.SequentialScan,
        });

    public IReadOnlyList<string> ReadNewLines()
    {
        if (!File.Exists(Path))
        {
            return [];
        }

        using var stream = OpenForSharedRead(Path);
        if (stream.Length < _offset)
        {
            // The file was truncated or replaced: start over.
            _offset = 0;
        }

        var pending = stream.Length - _offset;
        if (pending <= 0)
        {
            return [];
        }

        var buffer = new byte[pending];
        stream.Seek(_offset, SeekOrigin.Begin);
        stream.ReadExactly(buffer);

        var lastNewLine = Array.LastIndexOf(buffer, (byte)'\n');
        if (lastNewLine < 0)
        {
            return [];
        }

        _offset += lastNewLine + 1;
        return Encoding.UTF8.GetString(buffer, 0, lastNewLine)
            .Split('\n')
            .Select(line => line.TrimEnd('\r'))
            .Where(line => line.Length > 0)
            .ToList();
    }
}
