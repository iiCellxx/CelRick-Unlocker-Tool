using System;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly ISettingsService _settings;
        private readonly IThemeService _themeService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private bool _isDarkTheme;

        [ObservableProperty]
        private bool _autoRefreshDevices;

        [ObservableProperty]
        private int _refreshIntervalSeconds;

        [ObservableProperty]
        private string _adbPath = string.Empty;

        [ObservableProperty]
        private string _fastbootPath = string.Empty;

        [ObservableProperty]
        private bool _confirmDestructiveOperations = true;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        public SettingsViewModel(
            ISettingsService settings,
            IThemeService themeService,
            ILoggingService logger)
        {
            _settings = settings;
            _themeService = themeService;
            _logger = logger;

            LoadSettings();
        }

        private void LoadSettings()
        {
            IsDarkTheme = _settings.IsDarkTheme;
            AutoRefreshDevices = _settings.AutoRefreshDevices;
            RefreshIntervalSeconds = _settings.RefreshIntervalSeconds;
            AdbPath = _settings.AdbPath;
            FastbootPath = _settings.FastbootPath;
            ConfirmDestructiveOperations = _settings.ConfirmDestructiveOperations;
            StatusMessage = string.Empty;
        }

        [RelayCommand]
        private void ThemeChanged()
        {
            _settings.IsDarkTheme = IsDarkTheme;
            if (IsDarkTheme)
                _themeService.SetDarkTheme();
            else
                _themeService.SetLightTheme();
            StatusMessage = "Theme updated.";
        }

        [RelayCommand]
        private void Save()
        {
            try
            {
                _settings.IsDarkTheme = IsDarkTheme;
                _settings.AutoRefreshDevices = AutoRefreshDevices;
                _settings.RefreshIntervalSeconds = RefreshIntervalSeconds;
                _settings.AdbPath = AdbPath;
                _settings.FastbootPath = FastbootPath;
                _settings.ConfirmDestructiveOperations = ConfirmDestructiveOperations;
                _settings.Save();

                if (IsDarkTheme)
                    _themeService.SetDarkTheme();
                else
                    _themeService.SetLightTheme();

                StatusMessage = "Settings saved.";
                _logger.Info("Settings saved by user.");
            }
            catch (Exception ex)
            {
                StatusMessage = "Failed to save settings.";
                _logger.Error("Failed to save settings", ex);
            }
        }
    }
}
