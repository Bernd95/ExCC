using System.IO;

namespace ExCC.Models;

public sealed class AppSettings
{
    public const int CurrentSchemaVersion = 1;

    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    public CalendarSettings Calendar { get; set; } = new();
    public GeneralSettings General { get; set; } = new();
    public LoggingSettings Logging { get; set; } = new();

    public static AppSettings CreateDefaults(int? year = null)
    {
        return new AppSettings
        {
            Calendar = new CalendarSettings
            {
                Year = year ?? DateTime.Now.Year
            }
        };
    }

    public string? Validate()
    {
        if (SchemaVersion != CurrentSchemaVersion)
        {
            return $"Die Konfigurationsversion {SchemaVersion} wird nicht unterstützt.";
        }

        if (Calendar is null)
        {
            return "Der Abschnitt „calendar“ fehlt oder ist ungültig.";
        }

        if (Calendar.Year is < 1900 or > 2100)
        {
            return "Das Kalenderjahr muss zwischen 1900 und 2100 liegen.";
        }

        if (string.IsNullOrWhiteSpace(Calendar.FederalState)
            || !CalendarSettings.FederalStates.Contains(Calendar.FederalState, StringComparer.Ordinal))
        {
            return "Das ausgewählte Bundesland ist ungültig.";
        }

        if (!double.IsFinite(Calendar.ColumnWidth) || Calendar.ColumnWidth <= 0 || Calendar.ColumnWidth > 255)
        {
            return "Die Spaltenbreite muss größer als 0 und höchstens 255 sein.";
        }

        if (string.IsNullOrWhiteSpace(Calendar.WeekendHolidayBackgroundColor)
            || string.IsNullOrWhiteSpace(Calendar.WeekendHolidayTextColor)
            || !CalendarSettings.ColorNames.Contains(Calendar.WeekendHolidayBackgroundColor, StringComparer.Ordinal)
            || !CalendarSettings.ColorNames.Contains(Calendar.WeekendHolidayTextColor, StringComparer.Ordinal))
        {
            return "Eine der ausgewählten Farben ist ungültig.";
        }

        if (Calendar.MarginsCm is null)
        {
            return "Die Seitenränder fehlen oder sind ungültig.";
        }

        foreach (var margin in new[]
                 {
                     Calendar.MarginsCm.Top,
                     Calendar.MarginsCm.Bottom,
                     Calendar.MarginsCm.Left,
                     Calendar.MarginsCm.Right
                 })
        {
            if (!double.IsFinite(margin) || margin < 0)
            {
                return "Jeder Seitenrand muss eine nichtnegative Zahl sein.";
            }
        }

        if (General is null || !string.Equals(General.Language, "de-DE", StringComparison.OrdinalIgnoreCase))
        {
            return "Die angegebene Sprache wird nicht unterstützt. Verfügbar ist derzeit de-DE.";
        }

        if (Logging is null || string.IsNullOrWhiteSpace(Logging.LogFileName))
        {
            return "Der Abschnitt „logging“ oder der Logdateiname fehlt.";
        }

        if (Path.IsPathRooted(Logging.LogFileName)
            || !string.Equals(Path.GetFileName(Logging.LogFileName), Logging.LogFileName, StringComparison.Ordinal)
            || Logging.LogFileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            return "Der Logdateiname darf nur einen Dateinamen enthalten.";
        }

        return null;
    }
}

public sealed class CalendarSettings
{
    public static readonly string[] FederalStates =
    [
        "Baden-Württemberg",
        "Bayern",
        "Berlin",
        "Brandenburg",
        "Bremen",
        "Hamburg",
        "Hessen",
        "Mecklenburg-Vorpommern",
        "Niedersachsen",
        "Nordrhein-Westfalen",
        "Rheinland-Pfalz",
        "Saarland",
        "Sachsen",
        "Sachsen-Anhalt",
        "Schleswig-Holstein",
        "Thüringen"
    ];

    public static readonly string[] ColorNames =
    [
        "Grau",
        "Rot",
        "Blau",
        "Grün",
        "Gelb",
        "Schwarz",
        "Weiß"
    ];

    public int Year { get; set; } = DateTime.Now.Year;
    public string FederalState { get; set; } = "Bayern";
    public double ColumnWidth { get; set; } = 23;
    public string WeekendHolidayBackgroundColor { get; set; } = "Grau";
    public string WeekendHolidayTextColor { get; set; } = "Schwarz";
    public MarginSettings MarginsCm { get; set; } = new();
}

public sealed class MarginSettings
{
    public double Top { get; set; } = 0.5;
    public double Bottom { get; set; } = 0.5;
    public double Left { get; set; } = 0.5;
    public double Right { get; set; } = 0.5;
}

public sealed class GeneralSettings
{
    public string Language { get; set; } = "de-DE";
}

public sealed class LoggingSettings
{
    public bool Enabled { get; set; }
    public string LogFileName { get; set; } = "ExCC.log";
}
