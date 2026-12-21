using System.Globalization;
using System.Windows;
using ExCC.Services;

namespace ExCC;

public partial class App : Application
{
    private AppLogger? _logger;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settingsService = new SettingsService();
        var loadResult = settingsService.LoadOrCreate();
        var settings = loadResult.Settings;

        var culture = CultureInfo.GetCultureInfo(settings.General.Language);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        if (loadResult.WarningMessage is not null)
        {
            MessageBox.Show(
                loadResult.WarningMessage,
                UiText.Get("WarningTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        _logger = new AppLogger(settings.Logging);
        ShowLogError(_logger.TryWriteInformation("Application started", out var logError), logError);

        var mainWindow = new MainWindow(settings, settingsService, _logger);
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_logger is not null)
        {
            ShowLogError(_logger.TryWriteInformation("Application stopped", out var logError), logError);
        }

        base.OnExit(e);
    }

    private static void ShowLogError(bool succeeded, string? errorMessage)
    {
        if (!succeeded && errorMessage is not null)
        {
            var message = $"{UiText.Get("LoggingWriteFailed")}{Environment.NewLine}{errorMessage}";
            MessageBox.Show(
                message,
                UiText.Get("WarningTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}

