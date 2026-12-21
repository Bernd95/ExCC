using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.CSharp.RuntimeBinder;
using ExCC.Models;

namespace ExCC.Services;

public sealed class ExcelCalendarService
{
    private const int XlWorkbookSingleWorksheet = -4167;
    private const int XlContinuous = 1;
    private const int XlThin = 2;
    private const int XlLeft = -4131;
    private const int XlCenter = -4108;

    private static readonly IReadOnlyDictionary<string, int> ExcelColors =
        new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["Grau"] = ToOleColor(192, 192, 192),
            ["Rot"] = ToOleColor(255, 0, 0),
            ["Blau"] = ToOleColor(0, 0, 255),
            ["Grün"] = ToOleColor(0, 255, 0),
            ["Gelb"] = ToOleColor(255, 255, 0),
            ["Schwarz"] = ToOleColor(0, 0, 0),
            ["Weiß"] = ToOleColor(255, 255, 255)
        };

    private readonly HolidayCalculator _holidayCalculator;

    public ExcelCalendarService(HolidayCalculator holidayCalculator)
    {
        _holidayCalculator = holidayCalculator;
    }

    public void CreateCalendar(AppSettings settings)
    {
        var excelType = Type.GetTypeFromProgID("Excel.Application", throwOnError: false);
        if (excelType is null)
        {
            throw new ExcelCalendarException(UiText.Get("ExcelNotInstalled"));
        }

        object? applicationObject = null;
        object? workbooksObject = null;
        object? workbookObject = null;
        object? worksheetObject = null;
        var completed = false;

        try
        {
            applicationObject = Activator.CreateInstance(excelType)
                ?? throw new ExcelCalendarException(UiText.Get("ExcelNotInstalled"));

            dynamic application = applicationObject;
            application.Visible = false;
            application.DisplayAlerts = false;

            workbooksObject = application.Workbooks;
            dynamic workbooks = workbooksObject;
            workbookObject = workbooks.Add(XlWorkbookSingleWorksheet);

            dynamic workbook = workbookObject;
            worksheetObject = workbook.Worksheets[1];
            dynamic worksheet = worksheetObject;
            worksheet.Name = "Tabelle1";

            PopulateWorksheet(worksheet, application, settings);

            application.DisplayAlerts = true;
            application.UserControl = true;
            application.Visible = true;
            completed = true;
        }
        catch (ExcelCalendarException exception)
        {
            var cleanupError = CloseFailedExcelInstance(workbookObject, applicationObject);
            if (cleanupError is not null)
            {
                throw new ExcelCalendarException(
                    $"{exception.Message}{Environment.NewLine}{cleanupError.Message}",
                    new AggregateException(exception, cleanupError));
            }

            throw;
        }
        catch (Exception exception) when (
            exception is COMException
            or InvalidOperationException
            or ArgumentException
            or RuntimeBinderException
            or System.Reflection.TargetInvocationException)
        {
            var cleanupError = CloseFailedExcelInstance(workbookObject, applicationObject);
            var details = cleanupError is null
                ? exception
                : new AggregateException(exception, cleanupError);
            throw new ExcelCalendarException(
                $"{UiText.Get("ExcelCreationFailed")}{Environment.NewLine}{exception.Message}",
                details);
        }
        finally
        {
            ReleaseComObject(worksheetObject);
            ReleaseComObject(workbookObject);
            ReleaseComObject(workbooksObject);
            ReleaseComObject(applicationObject);
        }

        if (!completed)
        {
            throw new ExcelCalendarException(UiText.Get("ExcelCreationFailed"));
        }
    }

    private void PopulateWorksheet(dynamic worksheet, dynamic application, AppSettings settings)
    {
        var year = settings.Calendar.Year;
        var state = settings.Calendar.FederalState;
        var holidays = _holidayCalculator.GetHolidays(year, state)
            .ToLookup(holiday => holiday.Date);
        var values = new object[35, 12];

        values[0, 0] = $"Kalender für {year}";
        values[0, 6] = $"Kalender für {year}";

        var culture = CultureInfo.GetCultureInfo("de-DE");
        for (var month = 1; month <= 12; month++)
        {
            values[2, month - 1] = culture.DateTimeFormat.GetMonthName(month);

            var daysInMonth = DateTime.DaysInMonth(year, month);
            for (var day = 1; day <= daysInMonth; day++)
            {
                var date = new DateOnly(year, month, day);
                var dayHolidays = holidays[date].ToArray();
                values[day + 2, month - 1] = CalendarDateFormatter.Format(date, dayHolidays);
            }
        }

        var footer = $"Feiertage: Bundesland {state}";
        values[34, 0] = footer;
        values[34, 6] = footer;

        object? allCellsObject = null;
        object? dayCellsObject = null;
        object? monthHeaderObject = null;
        object? titleObject = null;
        object? footerObject = null;

        try
        {
            allCellsObject = worksheet.Range["A1:L35"];
            ((dynamic)allCellsObject).Value2 = values;
            ApplyBaseFormatting(allCellsObject);

            dayCellsObject = worksheet.Range["A4:L34"];
            ApplyDayFormatting(dayCellsObject);

            monthHeaderObject = worksheet.Range["A3:L3"];
            ApplyMonthHeaderFormatting(monthHeaderObject);

            titleObject = worksheet.Range["A1"];
            ApplyTitleFormatting(titleObject);
            ReleaseComObject(titleObject);
            titleObject = worksheet.Range["G1"];
            ApplyTitleFormatting(titleObject);

            footerObject = worksheet.Range["A35"];
            ApplyFooterFormatting(footerObject);
            ReleaseComObject(footerObject);
            footerObject = worksheet.Range["G35"];
            ApplyFooterFormatting(footerObject);

            var columnObject = worksheet.Columns["A:L"];
            try
            {
                ((dynamic)columnObject).ColumnWidth = settings.Calendar.ColumnWidth;
            }
            finally
            {
                ReleaseComObject(columnObject);
            }

            var titleRowObject = worksheet.Rows["1:1"];
            try
            {
                ((dynamic)titleRowObject).RowHeight = 25;
            }
            finally
            {
                ReleaseComObject(titleRowObject);
            }

            var headerRowObject = worksheet.Rows["3:3"];
            try
            {
                ((dynamic)headerRowObject).RowHeight = 23;
            }
            finally
            {
                ReleaseComObject(headerRowObject);
            }

            var dayRowsObject = worksheet.Rows["4:34"];
            try
            {
                ((dynamic)dayRowsObject).RowHeight = 20;
            }
            finally
            {
                ReleaseComObject(dayRowsObject);
            }

            FormatSpecialDays(worksheet, holidays, settings);
            ApplyPageSetup(worksheet, application, settings);

            var firstCellObject = worksheet.Range["A1"];
            try
            {
                ((dynamic)firstCellObject).Select();
            }
            finally
            {
                ReleaseComObject(firstCellObject);
            }
        }
        finally
        {
            ReleaseComObject(footerObject);
            ReleaseComObject(titleObject);
            ReleaseComObject(monthHeaderObject);
            ReleaseComObject(dayCellsObject);
            ReleaseComObject(allCellsObject);
        }
    }

    private static void ApplyBaseFormatting(object rangeObject)
    {
        dynamic range = rangeObject;
        var fontObject = range.Font;
        var font = (dynamic)fontObject;
        try
        {
            font.Name = "Aptos Narrow";
            font.Size = 8;
            font.Color = ExcelColors["Schwarz"];
        }
        finally
        {
            ReleaseComObject(fontObject);
        }

        range.HorizontalAlignment = XlLeft;
        range.VerticalAlignment = XlCenter;

    }

    private static void ApplyDayFormatting(object rangeObject)
    {
        dynamic range = rangeObject;
        var interiorObject = range.Interior;
        dynamic interior = interiorObject;
        try
        {
            interior.Color = ExcelColors["Weiß"];
        }
        finally
        {
            ReleaseComObject(interiorObject);
        }

        ApplyCellBorders(rangeObject);
    }

    private static void ApplyMonthHeaderFormatting(object rangeObject)
    {
        dynamic range = rangeObject;
        var fontObject = range.Font;
        dynamic font = fontObject;
        try
        {
            font.Name = "Aptos Narrow";
            font.Size = 11;
            font.Bold = true;
            font.Color = ExcelColors["Weiß"];
        }
        finally
        {
            ReleaseComObject(fontObject);
        }

        var interiorObject = range.Interior;
        dynamic interior = interiorObject;
        try
        {
            interior.Color = ExcelColors["Schwarz"];
        }
        finally
        {
            ReleaseComObject(interiorObject);
        }

        ApplyCellBorders(rangeObject);
    }

    private static void ApplyTitleFormatting(object rangeObject)
    {
        dynamic range = rangeObject;
        var fontObject = range.Font;
        dynamic font = fontObject;
        try
        {
            font.Name = "Aptos Narrow";
            font.Size = 14;
            font.Bold = true;
        }
        finally
        {
            ReleaseComObject(fontObject);
        }
    }

    private static void ApplyFooterFormatting(object rangeObject)
    {
        dynamic range = rangeObject;
        var fontObject = range.Font;
        dynamic font = fontObject;
        try
        {
            font.Name = "Aptos Narrow";
            font.Size = 8;
            font.Color = ExcelColors["Schwarz"];
        }
        finally
        {
            ReleaseComObject(fontObject);
        }
    }

    private static void ApplyCellBorders(object rangeObject)
    {
        dynamic range = rangeObject;
        var bordersObject = range.Borders;
        dynamic borders = bordersObject;
        try
        {
            borders.LineStyle = XlContinuous;
            borders.Weight = XlThin;
            borders.Color = ExcelColors["Schwarz"];
        }
        finally
        {
            ReleaseComObject(bordersObject);
        }
    }

    private static void FormatSpecialDays(
        dynamic worksheet,
        ILookup<DateOnly, HolidayInfo> holidays,
        AppSettings settings)
    {
        var year = settings.Calendar.Year;
        var backgroundColor = ExcelColors[settings.Calendar.WeekendHolidayBackgroundColor];
        var textColor = ExcelColors[settings.Calendar.WeekendHolidayTextColor];

        for (var month = 1; month <= 12; month++)
        {
            var daysInMonth = DateTime.DaysInMonth(year, month);
            for (var day = 1; day <= daysInMonth; day++)
            {
                var date = new DateOnly(year, month, day);
                var dayHolidays = holidays[date].ToArray();
                var isWeekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
                var useSpecialColors = isWeekend || dayHolidays.Any(holiday => !holiday.IsRegional);

                if (!useSpecialColors && dayHolidays.Length == 0)
                {
                    continue;
                }

                var cellAddress = $"{GetColumnName(month)}{day + 3}";
                object? cellObject = worksheet.Range[cellAddress];
                dynamic cell = cellObject;
                try
                {
                    var fontObject = cell.Font;
                    dynamic font = fontObject;
                    try
                    {
                        if (useSpecialColors)
                        {
                            font.Color = textColor;
                        }

                        if (dayHolidays.Length > 0)
                        {
                            font.Italic = true;
                        }
                    }
                    finally
                    {
                        ReleaseComObject(fontObject);
                    }

                    if (useSpecialColors)
                    {
                        var interiorObject = cell.Interior;
                        dynamic interior = interiorObject;
                        try
                        {
                            interior.Color = backgroundColor;
                        }
                        finally
                        {
                            ReleaseComObject(interiorObject);
                        }
                    }
                }
                finally
                {
                    ReleaseComObject(cellObject);
                }
            }
        }
    }

    private static void ApplyPageSetup(dynamic worksheet, dynamic application, AppSettings settings)
    {
        object pageSetupObject = worksheet.PageSetup;
        dynamic pageSetup = pageSetupObject;
        try
        {
            pageSetup.LeftHeader = string.Empty;
            pageSetup.CenterHeader = string.Empty;
            pageSetup.RightHeader = string.Empty;
            pageSetup.LeftFooter = string.Empty;
            pageSetup.CenterFooter = string.Empty;
            pageSetup.RightFooter = string.Empty;
            pageSetup.TopMargin = application.CentimetersToPoints(settings.Calendar.MarginsCm.Top);
            pageSetup.BottomMargin = application.CentimetersToPoints(settings.Calendar.MarginsCm.Bottom);
            pageSetup.LeftMargin = application.CentimetersToPoints(settings.Calendar.MarginsCm.Left);
            pageSetup.RightMargin = application.CentimetersToPoints(settings.Calendar.MarginsCm.Right);
        }
        finally
        {
            ReleaseComObject(pageSetupObject);
        }
    }

    private static Exception? CloseFailedExcelInstance(object? workbookObject, object? applicationObject)
    {
        var errors = new List<Exception>();

        if (workbookObject is not null)
        {
            try
            {
                ((dynamic)workbookObject).Close(false);
            }
            catch (COMException exception)
            {
                errors.Add(exception);
            }
        }

        if (applicationObject is not null)
        {
            try
            {
                ((dynamic)applicationObject).Quit();
            }
            catch (COMException exception)
            {
                errors.Add(exception);
            }
        }

        return errors.Count == 0 ? null : new AggregateException(errors);
    }

    private static void ReleaseComObject(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            Marshal.ReleaseComObject(value);
        }
    }

    private static string GetColumnName(int columnNumber)
    {
        var dividend = columnNumber;
        var columnName = string.Empty;
        while (dividend > 0)
        {
            var modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar('A' + modulo) + columnName;
            dividend = (dividend - modulo) / 26;
        }

        return columnName;
    }

    private static int ToOleColor(byte red, byte green, byte blue)
    {
        return red | (green << 8) | (blue << 16);
    }
}

public sealed class ExcelCalendarException : Exception
{
    public ExcelCalendarException(string message)
        : base(message)
    {
    }

    public ExcelCalendarException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
