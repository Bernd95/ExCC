using System.IO;

namespace ExCC.Services;

public static class ApplicationPaths
{
    public static string ExecutableDirectory { get; } = GetExecutableDirectory();

    private static string GetExecutableDirectory()
    {
        var executablePath = Environment.ProcessPath;
        return executablePath is null
            ? AppContext.BaseDirectory
            : Path.GetDirectoryName(executablePath) ?? AppContext.BaseDirectory;
    }
}
