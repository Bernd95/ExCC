namespace ExCC.Services;

public sealed record HolidayInfo(DateOnly Date, string Name, bool IsRegional)
{
    public string DisplayName => IsRegional ? $"({Name})" : Name;
}

public sealed class HolidayCalculator
{
    private static readonly HashSet<string> ReformationDayStates =
    [
        "Brandenburg",
        "Bremen",
        "Hamburg",
        "Mecklenburg-Vorpommern",
        "Niedersachsen",
        "Sachsen",
        "Sachsen-Anhalt",
        "Schleswig-Holstein",
        "Thüringen"
    ];

    public IReadOnlyList<HolidayInfo> GetHolidays(int year, string federalState)
    {
        if (year is < 1900 or > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Das Jahr muss zwischen 1900 und 2100 liegen.");
        }

        if (!Models.CalendarSettings.FederalStates.Contains(federalState, StringComparer.Ordinal))
        {
            throw new ArgumentException("Das Bundesland ist ungültig.", nameof(federalState));
        }

        var easterSunday = GetEasterSunday(year);
        var holidays = new List<HolidayInfo>
        {
            Holiday(year, 1, 1, "Neujahr"),
            Holiday(easterSunday.AddDays(-2), "Karfreitag"),
            Holiday(easterSunday.AddDays(1), "Ostermontag"),
            Holiday(year, 5, 1, "Tag der Arbeit"),
            Holiday(easterSunday.AddDays(39), "Christi Himmelfahrt"),
            Holiday(easterSunday.AddDays(50), "Pfingstmontag"),
            Holiday(year, 10, 3, "Tag der Deutschen Einheit"),
            Holiday(year, 12, 25, "1. Weihnachtstag"),
            Holiday(year, 12, 26, "2. Weihnachtstag")
        };

        if (federalState is "Baden-Württemberg" or "Bayern" or "Sachsen-Anhalt")
        {
            holidays.Add(Holiday(year, 1, 6, "Heilige Drei Könige"));
        }

        if (federalState is "Baden-Württemberg" or "Bayern" or "Hessen"
            or "Nordrhein-Westfalen" or "Rheinland-Pfalz" or "Saarland")
        {
            holidays.Add(Holiday(easterSunday.AddDays(60), "Fronleichnam"));
        }
        else if (federalState is "Sachsen" or "Thüringen")
        {
            holidays.Add(Holiday(easterSunday.AddDays(60), "Fronleichnam", isRegional: true));
        }

        if (federalState is "Baden-Württemberg" or "Bayern" or "Nordrhein-Westfalen"
            or "Rheinland-Pfalz" or "Saarland")
        {
            holidays.Add(Holiday(year, 11, 1, "Allerheiligen"));
        }

        if (federalState == "Bayern")
        {
            holidays.Add(Holiday(year, 8, 15, "Mariä Himmelfahrt", isRegional: true));
            holidays.Add(Holiday(year, 8, 8, "Augsburger Friedensfest", isRegional: true));
        }
        else if (federalState == "Saarland")
        {
            holidays.Add(Holiday(year, 8, 15, "Mariä Himmelfahrt"));
        }

        if (ReformationDayStates.Contains(federalState))
        {
            holidays.Add(Holiday(year, 10, 31, "Reformationstag"));
        }

        if (federalState == "Sachsen")
        {
            holidays.Add(Holiday(GetRepentanceAndPrayerDay(year), "Buß- und Bettag"));
        }

        if (federalState is "Berlin" or "Mecklenburg-Vorpommern")
        {
            holidays.Add(Holiday(year, 3, 8, "Internationaler Frauentag"));
        }

        if (federalState == "Thüringen")
        {
            holidays.Add(Holiday(year, 9, 20, "Weltkindertag"));
        }

        if (federalState == "Brandenburg")
        {
            holidays.Add(Holiday(easterSunday, "Ostersonntag"));
            holidays.Add(Holiday(easterSunday.AddDays(49), "Pfingstsonntag"));
        }

        return holidays.OrderBy(holiday => holiday.Date).ToArray();
    }

    public static DateOnly GetEasterSunday(int year)
    {
        if (year is < 1900 or > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Das Jahr muss zwischen 1900 und 2100 liegen.");
        }

        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var d = b / 4;
        var e = b % 4;
        var f = (b + 8) / 25;
        var g = (b - f + 1) / 3;
        var h = (19 * a + b - d - g + 15) % 30;
        var i = c / 4;
        var k = c % 4;
        var l = (32 + 2 * e + 2 * i - h - k) % 7;
        var m = (a + 11 * h + 22 * l) / 451;
        var month = (h + l - 7 * m + 114) / 31;
        var day = ((h + l - 7 * m + 114) % 31) + 1;
        return new DateOnly(year, month, day);
    }

    public static DateOnly GetRepentanceAndPrayerDay(int year)
    {
        if (year is < 1900 or > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Das Jahr muss zwischen 1900 und 2100 liegen.");
        }

        var date = new DateOnly(year, 11, 22);
        while (date.DayOfWeek != DayOfWeek.Wednesday)
        {
            date = date.AddDays(-1);
        }

        return date;
    }

    private static HolidayInfo Holiday(int year, int month, int day, string name, bool isRegional = false)
    {
        return Holiday(new DateOnly(year, month, day), name, isRegional);
    }

    private static HolidayInfo Holiday(DateOnly date, string name, bool isRegional = false)
    {
        return new HolidayInfo(date, name, isRegional);
    }
}
