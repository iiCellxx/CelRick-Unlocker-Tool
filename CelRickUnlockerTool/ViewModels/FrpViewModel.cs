using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class FrpViewModel : ObservableObject
    {
        private readonly IDeviceDetectionService _deviceService;
        private readonly ICompatibilityService _compatibilityService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _compatText = "Connect a device to see compatibility information.";

        [ObservableProperty]
        private string _deviceBrand = "—";

        [ObservableProperty]
        private string _deviceModel = "—";

        [ObservableProperty]
        private string _guidanceNotes = string.Empty;

        [ObservableProperty]
        private bool _hasDevice;

        [ObservableProperty]
        private bool _frpSupported;

        public FrpViewModel(
            IDeviceDetectionService deviceService,
            ICompatibilityService compatibilityService,
            ILoggingService logger)
        {
            _deviceService = deviceService;
            _compatibilityService = compatibilityService;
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
                CompatText = "Connect a device to see compatibility information.";
                DeviceBrand = "—";
                DeviceModel = "—";
                GuidanceNotes = string.Empty;
                FrpSupported = false;
                return;
            }

            HasDevice = true;
            DeviceBrand = string.IsNullOrWhiteSpace(device.Brand) ? "Unknown" : device.Brand;
            DeviceModel = string.IsNullOrWhiteSpace(device.Model) ? "Unknown" : device.Model;

            var profile = _compatibilityService.FindProfile(device.Brand, device.Model);
            if (profile != null)
            {
                CompatText = $"{profile.Brand} {profile.Model} — FRP recovery: official manufacturer channels only.";
                GuidanceNotes = profile.FrpGuidanceNotes ?? "Use official manufacturer account recovery.";
                FrpSupported = profile.SupportedOperations.Contains("FactoryResetGuidance", StringComparer.OrdinalIgnoreCase);
            }
            else
            {
                CompatText = $"{device.Brand} {device.Model} — No compatibility profile. Use official manufacturer recovery.";
                GuidanceNotes = "Use manufacturer official account recovery channels. No unauthorized bypass.";
                FrpSupported = false;
            }
        }

        [RelayCommand]
        private void OpenOfficialGuidance()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://support.google.com/accounts/answer/7633244",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to open official FRP guidance", ex);
            }
        }
    }
}
