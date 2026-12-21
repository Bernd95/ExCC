using System.Globalization;

namespace ExCC.Services;

public static class CalendarDateFormatter
{
    private static readonly IReadOnlyDictionary<DayOfWeek, string> WeekdayNames =
        new Dictionary<DayOfWeek, string>
        {
            [DayOfWeek.Monday] = "Mo",
            [DayOfWeek.Tuesday] = "Di",
            [DayOfWeek.Wednesday] = "Mi",
            [DayOfWeek.Thursday] = "Do",
            [DayOfWeek.Friday] = "Fr",
            [DayOfWeek.Saturday] = "Sa",
            [DayOfWeek.Sunday] = "So"
        };

    public static string Format(DateOnly date, IReadOnlyList<HolidayInfo> holidays)
    {
        var parts = new List<string>
        {
            date.Day.ToString(CultureInfo.InvariantCulture),
            WeekdayNames[date.DayOfWeek]
        };

        parts.AddRange(holidays.Select(holiday => holiday.DisplayName));

        if (date.DayOfWeek == DayOfWeek.Monday || (date.Month == 1 && date.Day == 1))
        {
            var isoWeek = ISOWeek.GetWeekOfYear(date.ToDateTime(TimeOnly.MinValue));
            parts.Add($"[{isoWeek}]");
        }

        return string.Join(" ", parts);
    }
}
