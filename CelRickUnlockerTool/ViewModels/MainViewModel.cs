using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Models;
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
        private readonly ICompatibilityService _compat;

        [ObservableProperty]
        private UserControl? _currentPage;

        // ---- Model list (left column) ----
        [ObservableProperty]
        private string _selectedBrand = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _modelHeader = "All models";

        [ObservableProperty]
        private bool _hasNoModels;

        [ObservableProperty]
        private DeviceProfile? _selectedProfile;

        [ObservableProperty]
        private string _selectedProfileSummary = "Select a model in the list to see its servicing profile.";

        public ObservableCollection<DeviceProfile> ModelItems { get; } = new();

        public string AppVersion => "v1.0.0";

        [ObservableProperty]
        private string _selectedNav = "Dashboard";

        [ObservableProperty]
        private string _connectionStatusText = "No device connected";

        [ObservableProperty]
        private string _deviceSummary = "—";

        public MainViewModel(
            IThemeService themeService,
            IDeviceDetectionService deviceService,
            ILoggingService logger,
            ICompatibilityService compat)
        {
            _themeService = themeService;
            _deviceService = deviceService;
            _logger = logger;
            _compat = compat;

            LoadModels();

            _deviceService.DeviceChanged += OnDeviceChanged;
            NavigateToDashboard();
        }

        partial void OnSearchTextChanged(string value) => LoadModels();

        partial void OnSelectedProfileChanged(DeviceProfile? value)
        {
            if (value == null)
            {
                SelectedProfileSummary = "Select a model in the list to see its servicing profile.";
                return;
            }

            SelectedProfileSummary =
                $"{value.Brand} {value.Model}\n" +
                $"Android {value.AndroidVersion}\n" +
                $"Chipset: {value.Chipset}\n" +
                $"Modes: {string.Join(", ", value.SupportedConnectionModes)}\n" +
                $"Drivers: {string.Join(", ", value.RequiredDrivers)}";
        }

        [RelayCommand]
        private void ClearSearch() => SearchText = string.Empty;

        private void LoadModels()
        {
            var source = string.IsNullOrWhiteSpace(SelectedBrand)
                ? _compat.GetAllProfiles()
                : _compat.GetProfilesByBrand(SelectedBrand);

            var q = SearchText?.Trim() ?? string.Empty;

            var filtered = source
                .Where(p => q.Length == 0
                    || p.Brand.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || p.Model.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || p.Codename.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || (p.Chipset ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Brand)
                .ThenBy(p => p.Model)
                .ToList();

            ModelItems.Clear();
            foreach (var profile in filtered)
                ModelItems.Add(profile);

            HasNoModels = filtered.Count == 0;
            ModelHeader = string.IsNullOrWhiteSpace(SelectedBrand)
                ? $"All models ({filtered.Count})"
                : $"{SelectedBrand} ({filtered.Count})";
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
        private void NavigateToDriversDownload()
        {
            SelectedNav = "DriversDownload";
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
            SelectedBrand = brand;
            LoadModels();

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
