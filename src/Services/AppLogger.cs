using System.IO;
using System.Text;
using ExCC.Models;

namespace ExCC.Services;

public sealed class AppLogger
{
    private const long MaximumFileSizeBytes = 1024 * 1024;
    private const int BackupCount = 3;

    private readonly object _sync = new();
    private readonly bool _enabled;
    private readonly string _logPath;
    private bool _failed;

    public AppLogger(LoggingSettings settings)
    {
        _enabled = settings.Enabled;
        _logPath = Path.Combine(ApplicationPaths.ExecutableDirectory, settings.LogFileName);
    }

    public bool TryWriteInformation(string message, out string? errorMessage)
    {
        return TryWrite("INFO", message, out errorMessage);
    }

    public bool TryWriteError(string context, Exception exception, out string? errorMessage)
    {
        var message = $"{context}: {exception.GetType().Name}: {exception.Message}";
        return TryWrite("ERROR", message, out errorMessage);
    }

    private bool TryWrite(string level, string message, out string? errorMessage)
    {
        errorMessage = null;
        if (!_enabled || _failed)
        {
            return true;
        }

        lock (_sync)
        {
            if (_failed)
            {
                return true;
            }

            try
            {
                var line = $"{DateTimeOffset.Now:O} [{level}] {message}{Environment.NewLine}";
                var byteCount = Encoding.UTF8.GetByteCount(line);
                RotateIfNeeded(byteCount);

                using var stream = new FileStream(_logPath, FileMode.Append, FileAccess.Write, FileShare.Read);
                using var writer = new StreamWriter(stream, new UTF8Encoding(false));
                writer.Write(line);
                return true;
            }
            catch (UnauthorizedAccessException exception)
            {
                _failed = true;
                errorMessage = exception.Message;
                return false;
            }
            catch (IOException exception)
            {
                _failed = true;
                errorMessage = exception.Message;
                return false;
            }
        }
    }

    private void RotateIfNeeded(int incomingByteCount)
    {
        if (!File.Exists(_logPath) || new FileInfo(_logPath).Length + incomingByteCount <= MaximumFileSizeBytes)
        {
            return;
        }

        for (var backupNumber = BackupCount; backupNumber >= 1; backupNumber--)
        {
            var sourcePath = backupNumber == 1 ? _logPath : GetBackupPath(backupNumber - 1);
            var destinationPath = GetBackupPath(backupNumber);

            if (File.Exists(destinationPath))
            {
                File.Delete(destinationPath);
            }

            if (File.Exists(sourcePath))
            {
                File.Move(sourcePath, destinationPath);
            }
        }
    }

    private string GetBackupPath(int backupNumber)
    {
        var directory = Path.GetDirectoryName(_logPath) ?? ApplicationPaths.ExecutableDirectory;
        var name = Path.GetFileNameWithoutExtension(_logPath);
        var extension = Path.GetExtension(_logPath);
        return Path.Combine(directory, $"{name}.{backupNumber}{extension}");
    }
}
