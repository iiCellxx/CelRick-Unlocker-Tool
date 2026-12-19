using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IDeviceDetectionService _deviceService;
        private readonly IAdbService _adbService;
        private readonly IFastbootService _fastbootService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _connectionStatusText = "No device connected";

        [ObservableProperty]
        private string _deviceSummary = "—";

        [ObservableProperty]
        private string _deviceBrand = "—";

        [ObservableProperty]
        private string _deviceModel = "—";

        [ObservableProperty]
        private string _androidVersion = "—";

        [ObservableProperty]
        private string _serialNumber = "—";

        [ObservableProperty]
        private string _connectionMode = "—";

        [ObservableProperty]
        private string _adbStatus = "ADB: —";

        [ObservableProperty]
        private string _fastbootStatus = "Fastboot: —";

        [ObservableProperty]
        private bool _isDeviceConnected;

        public DashboardViewModel(
            IDeviceDetectionService deviceService,
            IAdbService adbService,
            IFastbootService fastbootService,
            ILoggingService logger)
        {
            _deviceService = deviceService;
            _adbService = adbService;
            _fastbootService = fastbootService;
            _logger = logger;

            _deviceService.DeviceChanged += OnDeviceChanged;

            _ = RefreshStatusAsync();
        }

        private async void OnDeviceChanged(object? sender, Models.DeviceInfo? device)
        {
            try
            {
                await App.Current.Dispatcher.InvokeAsync(() => UpdateDeviceInfo(device));
            }
            catch
            {
                // Ignore dispatcher failures during shutdown
            }
        }

        private void UpdateDeviceInfo(Models.DeviceInfo? device)
        {
            if (device == null || !device.IsConnected)
            {
                ConnectionStatusText = "No device connected";
                DeviceSummary = "—";
                DeviceBrand = "—";
                DeviceModel = "—";
                AndroidVersion = "—";
                SerialNumber = "—";
                ConnectionMode = "—";
                IsDeviceConnected = false;
                return;
            }

            ConnectionStatusText = $"{device.Status} via {device.ConnectionMode}";
            DeviceSummary = device.DisplayName;
            DeviceBrand = string.IsNullOrWhiteSpace(device.Brand) ? "—" : device.Brand;
            DeviceModel = string.IsNullOrWhiteSpace(device.Model) ? "—" : device.Model;
            AndroidVersion = string.IsNullOrWhiteSpace(device.AndroidVersion) ? "—" : device.AndroidVersion;
            SerialNumber = string.IsNullOrWhiteSpace(device.SerialNumber) ? "—" : device.SerialNumber;
            ConnectionMode = device.ConnectionMode.ToString();
            IsDeviceConnected = true;
        }

        [RelayCommand]
        private async Task RefreshStatusAsync()
        {
            try
            {
                var adbOk = await _adbService.IsAdbAvailableAsync();
                AdbStatus = adbOk ? "ADB: available" : "ADB: not found";

                var fbOk = await _fastbootService.IsFastbootAvailableAsync();
                FastbootStatus = fbOk ? "Fastboot: available" : "Fastboot: not found";

                var device = await _deviceService.RefreshAsync();
                UpdateDeviceInfo(device);
            }
            catch (Exception ex)
            {
                _logger.Error("Dashboard refresh failed", ex);
            }
        }
    }
}
