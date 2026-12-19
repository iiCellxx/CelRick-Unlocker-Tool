using System;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class HardResetViewModel : ObservableObject
    {
        private readonly IDeviceDetectionService _deviceService;
        private readonly IAdbService _adbService;
        private readonly ICompatibilityService _compatibilityService;
        private readonly ILoggingService _logger;
        private readonly IOperationHistoryService _historyService;

        [ObservableProperty]
        private string _deviceStatusText = "No device connected.";

        [ObservableProperty]
        private string _compatStatusText = string.Empty;

        [ObservableProperty]
        private string _resultText = string.Empty;

        [ObservableProperty]
        private bool _isAdbResetEnabled;

        [ObservableProperty]
        private bool _hasDevice;

        public HardResetViewModel(
            IDeviceDetectionService deviceService,
            IAdbService adbService,
            ICompatibilityService compatibilityService,
            ILoggingService logger,
            IOperationHistoryService historyService)
        {
            _deviceService = deviceService;
            _adbService = adbService;
            _compatibilityService = compatibilityService;
            _logger = logger;
            _historyService = historyService;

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
                DeviceStatusText = "No device connected.";
                CompatStatusText = string.Empty;
                IsAdbResetEnabled = false;
                return;
            }

            HasDevice = true;
            DeviceStatusText = $"{device.DisplayName} — {device.Status} via {device.ConnectionMode}";
            SerialNumber = device.SerialNumber;

            var profile = _compatibilityService.FindProfile(device.Brand, device.Model);
            if (profile != null)
            {
                CompatStatusText = $"Profile: {profile.Brand} {profile.Model}";
                IsAdbResetEnabled = profile.SupportsAdbReset && device.ConnectionMode == Models.ConnectionMode.ADB && device.IsAuthorized;
            }
            else
            {
                CompatStatusText = "No compatibility profile for this device.";
                IsAdbResetEnabled = device.ConnectionMode == Models.ConnectionMode.ADB && device.IsAuthorized;
            }
        }

        [ObservableProperty]
        private string _serialNumber = string.Empty;

        [RelayCommand]
        private async Task AdbResetAsync()
        {
            if (!HasDevice)
            {
                ResultText = "No device connected.";
                return;
            }

            var confirm = MessageBox.Show(
                "⚠ DATA LOSS WARNING\n\n" +
                "A factory reset will erase ALL user data on the device (apps, photos, accounts, settings).\n" +
                "This action cannot be undone.\n\n" +
                $"Target: {SerialNumber}\n\n" +
                "Only proceed on devices you own or are authorized to service.\n\n" +
                "Continue?",
                "Confirm Factory Reset",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (confirm != MessageBoxResult.Yes)
            {
                ResultText = "Factory reset cancelled by user.";
                return;
            }

            // Second confirmation
            var confirm2 = MessageBox.Show(
                "This is your final confirmation.\n\n" +
                "All data will be permanently erased. Continue?",
                "Final Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Stop,
                MessageBoxResult.No);

            if (confirm2 != MessageBoxResult.Yes)
            {
                ResultText = "Factory reset cancelled by user.";
                return;
            }

            ResultText = "Performing factory reset...";
            _logger.Info($"Starting factory reset on {SerialNumber}");

            try
            {
                var start = DateTime.Now;
                var output = await _adbService.ExecuteOnDeviceAsync(SerialNumber, "recovery --wipe_data", 60000);
                var duration = DateTime.Now - start;

                var log = new Models.OperationLog
                {
                    DeviceBrand = string.Empty,
                    DeviceModel = string.Empty,
                    OperationName = "Hard Reset (ADB)",
                    Status = Models.OperationStatus.Success,
                    Duration = duration,
                    Details = output
                };
                // Try to fill brand/model from device
                var current = _deviceService.CurrentDevice;
                if (current != null)
                {
                    log.DeviceBrand = current.Brand;
                    log.DeviceModel = current.Model;
                }
                _historyService.Add(log);

                ResultText = $"Factory reset completed in {duration.TotalSeconds:0.0} s.\n{output}";
                _logger.Info($"Factory reset completed on {SerialNumber}");
            }
            catch (Exception ex)
            {
                var log = new Models.OperationLog
                {
                    DeviceBrand = string.Empty,
                    DeviceModel = string.Empty,
                    OperationName = "Hard Reset (ADB)",
                    Status = Models.OperationStatus.Failed,
                    ErrorMessage = ex.Message,
                    Details = ex.ToString()
                };
                var current = _deviceService.CurrentDevice;
                if (current != null)
                {
                    log.DeviceBrand = current.Brand;
                    log.DeviceModel = current.Model;
                }
                _historyService.Add(log);

                ResultText = $"Factory reset failed: {ex.Message}";
                _logger.Error($"Factory reset failed on {SerialNumber}", ex);
            }
        }

        [RelayCommand]
        private void Guidance()
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://developer.android.com/studio/run/win-usb",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ResultText = $"Unable to open guidance: {ex.Message}";
                _logger.Error("Failed to open recovery guidance", ex);
            }
        }
    }
}
