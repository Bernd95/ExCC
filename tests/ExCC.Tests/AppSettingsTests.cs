using ExCC.Models;
using Xunit;

namespace ExCC.Tests;

public sealed class AppSettingsTests
{
    [Fact]
    public void DefaultsMatchTheSpecification()
    {
        var settings = AppSettings.CreateDefaults(2026);

        Assert.Equal(2026, settings.Calendar.Year);
        Assert.Equal("Bayern", settings.Calendar.FederalState);
        Assert.Equal(23, settings.Calendar.ColumnWidth);
        Assert.Equal("Grau", settings.Calendar.WeekendHolidayBackgroundColor);
        Assert.Equal("Schwarz", settings.Calendar.WeekendHolidayTextColor);
        Assert.Equal(0.5, settings.Calendar.MarginsCm.Top);
        Assert.Equal("de-DE", settings.General.Language);
        Assert.False(settings.Logging.Enabled);
        Assert.Equal("ExCC.log", settings.Logging.LogFileName);
        Assert.Null(settings.Validate());
    }

    [Fact]
    public void RejectsUnsupportedConfigurationVersion()
    {
        var settings = AppSettings.CreateDefaults(2026);
        settings.SchemaVersion++;

        Assert.Contains("Konfigurationsversion", settings.Validate());
    }

    [Fact]
    public void RejectsLogPathsOutsideTheApplicationDirectory()
    {
        var settings = AppSettings.CreateDefaults(2026);
        settings.Logging.LogFileName = "..\\outside.log";

        Assert.Contains("nur einen Dateinamen", settings.Validate());
    }
}
