using System.IO;
using System.Text.Json;
using ExCC.Models;

namespace ExCC.Services;

public sealed record SettingsLoadResult(AppSettings Settings, string? WarningMessage);

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string _settingsPath;
    private readonly string _directoryPath;

    public SettingsService()
    {
        _directoryPath = ApplicationPaths.ExecutableDirectory;
        _settingsPath = Path.Combine(_directoryPath, "config.json");
    }

    public SettingsLoadResult LoadOrCreate()
    {
        var defaults = AppSettings.CreateDefaults();
        if (!TryCheckDirectoryWritable(out var writeError))
        {
            return new SettingsLoadResult(defaults, writeError);
        }

        if (!File.Exists(_settingsPath))
        {
            try
            {
                Save(defaults);
            }
            catch (UnauthorizedAccessException exception)
            {
                return new SettingsLoadResult(defaults, CreateWriteWarning(exception.Message));
            }
            catch (IOException exception)
            {
                return new SettingsLoadResult(defaults, CreateWriteWarning(exception.Message));
            }

            return new SettingsLoadResult(defaults, null);
        }

        AppSettings? settings;
        try
        {
            var json = File.ReadAllText(_settingsPath);
            settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            return new SettingsLoadResult(
                defaults,
                $"Die Datei config.json ist ungültig. ExCC verwendet Standardwerte. Details: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            return new SettingsLoadResult(
                defaults,
                $"Die Datei config.json kann nicht gelesen werden. ExCC verwendet Standardwerte. Details: {exception.Message}");
        }
        catch (IOException exception)
        {
            return new SettingsLoadResult(
                defaults,
                $"Die Datei config.json kann nicht gelesen werden. ExCC verwendet Standardwerte. Details: {exception.Message}");
        }

        if (settings is null)
        {
            return new SettingsLoadResult(defaults, "Die Datei config.json enthält keine Einstellungen. ExCC verwendet Standardwerte.");
        }

        var validationError = settings.Validate();
        if (validationError is not null)
        {
            return new SettingsLoadResult(
                defaults,
                $"{validationError} ExCC verwendet Standardwerte.");
        }

        settings.Calendar.Year = DateTime.Now.Year;
        return new SettingsLoadResult(settings, null);
    }

    public void Save(AppSettings settings)
    {
        var validationError = settings.Validate();
        if (validationError is not null)
        {
            throw new InvalidDataException($"Die Einstellungen können nicht gespeichert werden. {validationError}");
        }

        var temporaryPath = Path.Combine(_directoryPath, $".config-{Guid.NewGuid():N}.tmp");
        var json = JsonSerializer.Serialize(settings, JsonOptions);

        try
        {
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, _settingsPath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private bool TryCheckDirectoryWritable(out string warning)
    {
        var testPath = Path.Combine(_directoryPath, $".excc-write-check-{Guid.NewGuid():N}.tmp");
        try
        {
            using (File.Create(testPath))
            {
            }

            File.Delete(testPath);
            warning = string.Empty;
            return true;
        }
        catch (UnauthorizedAccessException exception)
        {
            warning = CreateWriteWarning(exception.Message);
            return false;
        }
        catch (IOException exception)
        {
            warning = CreateWriteWarning(exception.Message);
            return false;
        }
    }

    private static string CreateWriteWarning(string details)
    {
        return $"Einstellungen können im Verzeichnis der Anwendung nicht gespeichert werden. " +
               $"ExCC wird vorübergehend mit Standardwerten fortgesetzt. Details: {details}";
    }
}
