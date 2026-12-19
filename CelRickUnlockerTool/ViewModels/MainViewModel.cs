using System;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;
using CelRickUnlockerTool.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IThemeService _themeService;
        private readonly IDeviceDetectionService _deviceService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private UserControl? _currentPage;

        [ObservableProperty]
        private string _selectedNav = "Dashboard";

        [ObservableProperty]
        private string _connectionStatusText = "No device connected";

        [ObservableProperty]
        private string _deviceSummary = "—";

        public MainViewModel(
            IThemeService themeService,
            IDeviceDetectionService deviceService,
            ILoggingService logger)
        {
            _themeService = themeService;
            _deviceService = deviceService;
            _logger = logger;

            _deviceService.DeviceChanged += OnDeviceChanged;
            NavigateToDashboard();
        }

        private void OnDeviceChanged(object? sender, Models.DeviceInfo? device)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                if (device == null || !device.IsConnected)
                {
                    ConnectionStatusText = "No device connected";
                    DeviceSummary = "—";
                }
                else
                {
                    ConnectionStatusText = $"{device.Status} via {device.ConnectionMode}";
                    DeviceSummary = device.DisplayName;
                }
            });
        }

        private TViewModel GetViewModel<TViewModel>() where TViewModel : class
            => App.Services.GetRequiredService<TViewModel>();

        [RelayCommand]
        private void NavigateToDashboard()
        {
            SelectedNav = "Dashboard";
            var page = new DashboardView { DataContext = GetViewModel<ViewModels.DashboardViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToDeviceInfo()
        {
            SelectedNav = "DeviceInfo";
            var page = new DeviceInfoView { DataContext = GetViewModel<ViewModels.DeviceInfoViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToFrp()
        {
            SelectedNav = "FRP";
            var page = new FrpView { DataContext = GetViewModel<ViewModels.FrpViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToHardReset()
        {
            SelectedNav = "HardReset";
            var page = new HardResetView { DataContext = GetViewModel<ViewModels.HardResetViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToAdb()
        {
            SelectedNav = "ADB";
            var page = new AdbToolsView { DataContext = GetViewModel<ViewModels.AdbToolsViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToFastboot()
        {
            SelectedNav = "Fastboot";
            var page = new FastbootToolsView { DataContext = GetViewModel<ViewModels.FastbootToolsViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToDrivers()
        {
            SelectedNav = "Drivers";
            var page = new DriverManagementView { DataContext = GetViewModel<ViewModels.DriverManagementViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToCompatibility()
        {
            SelectedNav = "Compatibility";
            var page = new CompatibilityView { DataContext = GetViewModel<ViewModels.CompatibilityViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToLogs()
        {
            SelectedNav = "Logs";
            var page = new LogsView { DataContext = GetViewModel<ViewModels.LogsViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToSettings()
        {
            SelectedNav = "Settings";
            var page = new SettingsView { DataContext = GetViewModel<ViewModels.SettingsViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToAbout()
        {
            SelectedNav = "About";
            var page = new AboutView { DataContext = GetViewModel<ViewModels.AboutViewModel>() };
            CurrentPage = page;
        }

        [RelayCommand]
        private void NavigateToBrand(string brand)
        {
            SelectedNav = "BrandTools";

            var vm = GetViewModel<ViewModels.BrandToolsViewModel>();
            vm.SetBrand(brand);

            // Wire navigation actions so brand tools can open other pages
            vm.NavigateToDeviceInfoAction = () => NavigateToDeviceInfo();
            vm.NavigateToAdbAction = () => NavigateToAdb();
            vm.NavigateToFastbootAction = () => NavigateToFastboot();
            vm.NavigateToHardResetAction = () => NavigateToHardReset();
            vm.NavigateToFrpAction = () => NavigateToFrp();
            vm.NavigateToDriversAction = () => NavigateToDrivers();
            vm.NavigateToCompatibilityAction = () => NavigateToCompatibility();

            var page = new BrandToolsView { DataContext = vm };
            CurrentPage = page;
        }

        [RelayCommand]
        private void ToggleTheme()
        {
            _themeService.ToggleTheme();
        }
    }
}
