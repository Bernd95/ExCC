using ExCC.Services;
using Xunit;

namespace ExCC.Tests;

public sealed class HolidayCalculatorTests
{
    private readonly HolidayCalculator _calculator = new();

    [Fact]
    public void CalculatesEasterBasedHolidaysFor2027()
    {
        var holidays = _calculator.GetHolidays(2027, "Bayern");

        Assert.Contains(holidays, holiday => holiday.Date == new DateOnly(2027, 3, 26) && holiday.Name == "Karfreitag");
        Assert.Contains(holidays, holiday => holiday.Date == new DateOnly(2027, 3, 29) && holiday.Name == "Ostermontag");
        Assert.Contains(holidays, holiday => holiday.Date == new DateOnly(2027, 5, 6) && holiday.Name == "Christi Himmelfahrt");
        Assert.Contains(holidays, holiday => holiday.Date == new DateOnly(2027, 5, 27) && holiday.Name == "Fronleichnam");
    }

    [Fact]
    public void MarksBavarianLocalHolidaysAsRegional()
    {
        var holidays = _calculator.GetHolidays(2027, "Bayern");

        Assert.Contains(holidays, holiday =>
            holiday.Date == new DateOnly(2027, 8, 15)
            && holiday.Name == "Mariä Himmelfahrt"
            && holiday.IsRegional);
        Assert.Contains(holidays, holiday =>
            holiday.Date == new DateOnly(2027, 8, 8)
            && holiday.Name == "Augsburger Friedensfest"
            && holiday.IsRegional);
    }

    [Fact]
    public void IncludesStateSpecificHolidays()
    {
        var berlinHolidays = _calculator.GetHolidays(2027, "Berlin");
        var saxonyHolidays = _calculator.GetHolidays(2027, "Sachsen");
        var brandenburgHolidays = _calculator.GetHolidays(2027, "Brandenburg");
        var thuringiaHolidays = _calculator.GetHolidays(2027, "Thüringen");

        Assert.Contains(berlinHolidays, holiday => holiday.Name == "Internationaler Frauentag");
        Assert.Contains(saxonyHolidays, holiday => holiday.Name == "Buß- und Bettag");
        Assert.Contains(brandenburgHolidays, holiday => holiday.Name == "Ostersonntag");
        Assert.Contains(brandenburgHolidays, holiday => holiday.Name == "Pfingstsonntag");
        Assert.Contains(thuringiaHolidays, holiday => holiday.Name == "Weltkindertag");
    }

    [Fact]
    public void UsesIsoWeekNumbersAtMondayAndStartOfYear()
    {
        var firstDay = CalendarDateFormatter.Format(new DateOnly(2027, 1, 1), []);
        var firstMonday = CalendarDateFormatter.Format(new DateOnly(2027, 1, 4), []);

        Assert.Equal("1 Fr [53]", firstDay);
        Assert.Equal("4 Mo [1]", firstMonday);
    }

    [Fact]
    public void WrapsRegionalHolidayNameInParentheses()
    {
        var holiday = new HolidayInfo(new DateOnly(2027, 8, 15), "Mariä Himmelfahrt", true);
        var text = CalendarDateFormatter.Format(holiday.Date, [holiday]);

        Assert.Equal("15 So (Mariä Himmelfahrt)", text);
    }

    [Fact]
    public void RejectsUnsupportedYearAndState()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.GetHolidays(1899, "Bayern"));
        Assert.Throws<ArgumentException>(() => _calculator.GetHolidays(2027, "Unbekannt"));
    }
}
