using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using ExCC.Models;
using ExCC.Services;

namespace ExCC;

public partial class MainWindow : Window
{
    private readonly SettingsService _settingsService;
    private readonly AppLogger _logger;
    private readonly ExcelCalendarService _excelCalendarService;
    private AppSettings _settings;

    public MainWindow(AppSettings settings, SettingsService settingsService, AppLogger logger)
    {
        InitializeComponent();

        _settings = settings;
        _settingsService = settingsService;
        _logger = logger;
        _excelCalendarService = new ExcelCalendarService(new HolidayCalculator());

        FederalStateComboBox.ItemsSource = CalendarSettings.FederalStates;
        BackgroundColorComboBox.ItemsSource = CalendarSettings.ColorNames;
        TextColorComboBox.ItemsSource = CalendarSettings.ColorNames;
        PopulateControls();
    }

    private void PopulateControls()
    {
        YearTextBox.Text = _settings.Calendar.Year.ToString(CultureInfo.InvariantCulture);
        FederalStateComboBox.SelectedItem = _settings.Calendar.FederalState;
        ColumnWidthTextBox.Text = _settings.Calendar.ColumnWidth.ToString(CultureInfo.CurrentCulture);
        BackgroundColorComboBox.SelectedItem = _settings.Calendar.WeekendHolidayBackgroundColor;
        TextColorComboBox.SelectedItem = _settings.Calendar.WeekendHolidayTextColor;
        TopMarginTextBox.Text = _settings.Calendar.MarginsCm.Top.ToString(CultureInfo.CurrentCulture);
        BottomMarginTextBox.Text = _settings.Calendar.MarginsCm.Bottom.ToString(CultureInfo.CurrentCulture);
        LeftMarginTextBox.Text = _settings.Calendar.MarginsCm.Left.ToString(CultureInfo.CurrentCulture);
        RightMarginTextBox.Text = _settings.Calendar.MarginsCm.Right.ToString(CultureInfo.CurrentCulture);
    }

    private async void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadSettings(out var settings, out var validationError))
        {
            ShowMessage(validationError, UiText.Get("ErrorTitle"), MessageBoxImage.Warning);
            return;
        }

        _settings = settings;
        SetCreationInProgress(true);

        try
        {
            WriteLogInformation("Calendar creation started");
            await RunOnStaThreadAsync(() => _excelCalendarService.CreateCalendar(_settings));
            StatusTextBlock.Text = UiText.Get("CalendarCreated");
            WriteLogInformation("Calendar creation completed");
        }
        catch (ExcelCalendarException exception)
        {
            WriteLogError("Calendar creation failed", exception);
            ShowMessage(exception.Message, UiText.Get("ErrorTitle"), MessageBoxImage.Error);
        }
        catch (COMException exception)
        {
            WriteLogError("Calendar creation failed", exception);
            ShowMessage(
                $"{UiText.Get("ExcelCreationFailed")}{Environment.NewLine}{exception.Message}",
                UiText.Get("ErrorTitle"),
                MessageBoxImage.Error);
        }
        finally
        {
            SetCreationInProgress(false);
        }
    }

    private void InfoButton_Click(object sender, RoutedEventArgs e)
    {
        var infoMessage = string.Join(
            Environment.NewLine,
            UiText.Get("InfoProductName"),
            $"{UiText.Get("InfoVersion")} {GetApplicationVersion()}",
            UiText.Get("InfoLicense"),
            UiText.Get("InfoAuthor"),
            UiText.Get("InfoSupport"));
        var infoWindow = new InfoWindow(infoMessage)
        {
            Owner = this
        };
        infoWindow.ShowDialog();
    }

    private void DocumentationButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream("ExCC.Resources.Nutzung.md")
                ?? throw new InvalidOperationException("Die eingebettete Nutzungsdokumentation wurde nicht gefunden.");
            using var reader = new StreamReader(stream);
            var markdown = reader.ReadToEnd();
            var documentationWindow = new DocumentationWindow(markdown)
            {
                Owner = this
            };
            documentationWindow.ShowDialog();
        }
        catch (IOException exception)
        {
            ShowMessage(
                $"{UiText.Get("DocumentationLoadFailed")}{Environment.NewLine}{exception.Message}",
                UiText.Get("ErrorTitle"),
                MessageBoxImage.Error);
        }
        catch (InvalidOperationException exception)
        {
            ShowMessage(
                $"{UiText.Get("DocumentationLoadFailed")}{Environment.NewLine}{exception.Message}",
                UiText.Get("ErrorTitle"),
                MessageBoxImage.Error);
        }
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (TryReadSettings(out var currentSettings, out var validationError))
        {
            _settings = currentSettings;
        }
        else
        {
            ShowMessage(
                $"{UiText.Get("InvalidValuesOnClose")}{Environment.NewLine}{validationError}",
                UiText.Get("WarningTitle"),
                MessageBoxImage.Warning);
        }

        try
        {
            _settingsService.Save(_settings);
        }
        catch (UnauthorizedAccessException exception)
        {
            ShowSettingsSaveError(exception);
        }
        catch (IOException exception)
        {
            ShowSettingsSaveError(exception);
        }
    }

    private bool TryReadSettings(out AppSettings settings, out string errorMessage)
    {
        settings = _settings;

        if (!int.TryParse(YearTextBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var year)
            || year is < 1900 or > 2100)
        {
            errorMessage = UiText.Get("InvalidYear");
            return false;
        }

        if (!TryParseNumber(ColumnWidthTextBox.Text, out var columnWidth)
            || columnWidth <= 0
            || columnWidth > 255)
        {
            errorMessage = UiText.Get("InvalidColumnWidth");
            return false;
        }

        if (!TryParseNumber(TopMarginTextBox.Text, out var top)
            || !TryParseNumber(BottomMarginTextBox.Text, out var bottom)
            || !TryParseNumber(LeftMarginTextBox.Text, out var left)
            || !TryParseNumber(RightMarginTextBox.Text, out var right)
            || top < 0
            || bottom < 0
            || left < 0
            || right < 0)
        {
            errorMessage = UiText.Get("InvalidMargin");
            return false;
        }

        if (FederalStateComboBox.SelectedItem is not string federalState
            || BackgroundColorComboBox.SelectedItem is not string backgroundColor
            || TextColorComboBox.SelectedItem is not string textColor)
        {
            errorMessage = UiText.Get("InvalidSelection");
            return false;
        }

        settings = new AppSettings
        {
            SchemaVersion = AppSettings.CurrentSchemaVersion,
            Calendar = new CalendarSettings
            {
                Year = year,
                FederalState = federalState,
                ColumnWidth = columnWidth,
                WeekendHolidayBackgroundColor = backgroundColor,
                WeekendHolidayTextColor = textColor,
                MarginsCm = new MarginSettings
                {
                    Top = top,
                    Bottom = bottom,
                    Left = left,
                    Right = right
                }
            },
            General = new GeneralSettings
            {
                Language = _settings.General.Language
            },
            Logging = new LoggingSettings
            {
                Enabled = _settings.Logging.Enabled,
                LogFileName = _settings.Logging.LogFileName
            }
        };

        errorMessage = settings.Validate() ?? string.Empty;
        return errorMessage.Length == 0;
    }

    private static bool TryParseNumber(string value, out double result)
    {
        return double.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out result)
               && double.IsFinite(result);
    }

    private static string GetApplicationVersion()
    {
        return typeof(MainWindow).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion
            ?? throw new InvalidOperationException("Die Programmversion ist nicht in der Anwendung hinterlegt.");
    }

    private void SetCreationInProgress(bool isInProgress)
    {
        CreateButton.IsEnabled = !isInProgress;
        BusyProgressBar.Visibility = isInProgress ? Visibility.Visible : Visibility.Collapsed;
        if (isInProgress)
        {
            StatusTextBlock.Text = UiText.Get("CalendarCreationInProgress");
        }
        else if (StatusTextBlock.Text == UiText.Get("CalendarCreationInProgress"))
        {
            StatusTextBlock.Text = string.Empty;
        }
    }

    private static Task RunOnStaThreadAsync(Action action)
    {
        var completionSource = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                action();
                completionSource.SetResult(true);
            }
            catch (Exception exception)
            {
                completionSource.SetException(exception);
            }
        })
        {
            IsBackground = true,
            Name = "ExCC Excel Automation"
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completionSource.Task;
    }

    private void WriteLogInformation(string message)
    {
        if (!_logger.TryWriteInformation(message, out var errorMessage))
        {
            ShowLogError(errorMessage);
        }
    }

    private void WriteLogError(string context, Exception exception)
    {
        if (!_logger.TryWriteError(context, exception, out var errorMessage))
        {
            ShowLogError(errorMessage);
        }
    }

    private void ShowLogError(string? errorMessage)
    {
        if (errorMessage is not null)
        {
            ShowMessage(
                $"{UiText.Get("LoggingWriteFailed")}{Environment.NewLine}{errorMessage}",
                UiText.Get("WarningTitle"),
                MessageBoxImage.Warning);
        }
    }

    private void ShowSettingsSaveError(Exception exception)
    {
        ShowMessage(
            $"{UiText.Get("SettingsSaveFailed")}{Environment.NewLine}{exception.Message}",
            UiText.Get("ErrorTitle"),
            MessageBoxImage.Error);
    }

    private static void ShowMessage(string message, string title, MessageBoxImage image)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, image);
    }
}
