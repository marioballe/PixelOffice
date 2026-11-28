namespace PixelOffice.Core.Tests;

internal static class RepositoryRoot
{
    /// <summary>Walks up from the test output folder to the folder holding <c>PixelOffice.slnx</c>.</summary>
    public static string Find()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "PixelOffice.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("PixelOffice.slnx not found above the test output folder.");
    }
}
