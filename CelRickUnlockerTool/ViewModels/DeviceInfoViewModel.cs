using System;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class DeviceInfoViewModel : ObservableObject
    {
        private readonly IDeviceDetectionService _deviceService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _manufacturer = "—";

        [ObservableProperty]
        private string _brand = "—";

        [ObservableProperty]
        private string _model = "—";

        [ObservableProperty]
        private string _codename = "—";

        [ObservableProperty]
        private string _androidVersion = "—";

        [ObservableProperty]
        private string _buildNumber = "—";

        [ObservableProperty]
        private string _serialNumber = "—";

        [ObservableProperty]
        private string _cpuArchitecture = "—";

        [ObservableProperty]
        private string _chipset = "—";

        [ObservableProperty]
        private string _connectionMode = "—";

        [ObservableProperty]
        private string _status = "—";

        [ObservableProperty]
        private string _authorized = "—";

        [ObservableProperty]
        private bool _hasDevice;

        [ObservableProperty]
        private string _emptyMessage = "Connect a device to view its information.";

        public DeviceInfoViewModel(
            IDeviceDetectionService deviceService,
            ILoggingService logger)
        {
            _deviceService = deviceService;
            _logger = logger;

            _deviceService.DeviceChanged += OnDeviceChanged;

            var current = _deviceService.CurrentDevice;
            if (current != null)
                ApplyDevice(current);
        }

        private async void OnDeviceChanged(object? sender, Models.DeviceInfo? device)
        {
            try
            {
                await Application.Current.Dispatcher.InvokeAsync(() => ApplyDevice(device));
            }
            catch
            {
                // Ignore during shutdown
            }
        }

        private void ApplyDevice(Models.DeviceInfo? device)
        {
            if (device == null || !device.IsConnected)
            {
                HasDevice = false;
                EmptyMessage = "No device connected.";
                ResetValues();
                return;
            }

            HasDevice = true;
            EmptyMessage = string.Empty;

            Manufacturer = string.IsNullOrWhiteSpace(device.Manufacturer) ? "—" : device.Manufacturer;
            Brand = string.IsNullOrWhiteSpace(device.Brand) ? "—" : device.Brand;
            Model = string.IsNullOrWhiteSpace(device.Model) ? "—" : device.Model;
            Codename = string.IsNullOrWhiteSpace(device.Codename) ? "—" : device.Codename;
            AndroidVersion = string.IsNullOrWhiteSpace(device.AndroidVersion) ? "—" : device.AndroidVersion;
            BuildNumber = string.IsNullOrWhiteSpace(device.BuildNumber) ? "—" : device.BuildNumber;
            SerialNumber = string.IsNullOrWhiteSpace(device.SerialNumber) ? "—" : device.SerialNumber;
            CpuArchitecture = string.IsNullOrWhiteSpace(device.CpuArchitecture) ? "—" : device.CpuArchitecture;
            Chipset = string.IsNullOrWhiteSpace(device.Chipset) ? "—" : device.Chipset;
            ConnectionMode = device.ConnectionMode.ToString();
            Status = device.Status.ToString();
            Authorized = device.IsAuthorized ? "Yes" : "No";
        }

        private void ResetValues()
        {
            Manufacturer = "—";
            Brand = "—";
            Model = "—";
            Codename = "—";
            AndroidVersion = "—";
            BuildNumber = "—";
            SerialNumber = "—";
            CpuArchitecture = "—";
            Chipset = "—";
            ConnectionMode = "—";
            Status = "—";
            Authorized = "—";
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            try
            {
                var device = await _deviceService.RefreshAsync();
                ApplyDevice(device);
            }
            catch (Exception ex)
            {
                _logger.Error("Device info refresh failed", ex);
            }
        }
    }
}
