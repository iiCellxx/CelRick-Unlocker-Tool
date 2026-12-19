using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CelRickUnlockerTool.Models;

namespace CelRickUnlockerTool.Services
{
    /// <summary>
    /// Detects Android devices via ADB and Fastboot.
    /// This is a foundation implementation. Real hardware testing is required.
    /// </summary>
    public class DeviceDetectionService : IDeviceDetectionService
    {
        private readonly ILoggingService _logger;
        private readonly ISettingsService _settings;
        private readonly IAdbService _adb;
        private readonly IFastbootService _fastboot;
        private CancellationTokenSource? _cts;
        private DeviceInfo? _current;

        public event EventHandler<DeviceInfo?>? DeviceChanged;

        public DeviceInfo? CurrentDevice => _current;
        public bool IsMonitoring => _cts != null && !_cts.IsCancellationRequested;

        public DeviceDetectionService(
            ILoggingService logger,
            ISettingsService settings,
            IAdbService adb,
            IFastbootService fastboot)
        {
            _logger = logger;
            _settings = settings;
            _adb = adb;
            _fastboot = fastboot;
        }

        public async Task StartMonitoringAsync()
        {
            if (IsMonitoring) return;

            _cts = new CancellationTokenSource();
            _logger.Info("Device monitoring started.");

            _ = Task.Run(async () =>
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        await RefreshAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.Error("Device refresh failed", ex);
                    }

                    await Task.Delay(TimeSpan.FromSeconds(_settings.RefreshIntervalSeconds), _cts.Token)
                        .ContinueWith(_ => { }); // swallow cancel
                }
            }, _cts.Token);
        }

        public void StopMonitoring()
        {
            _cts?.Cancel();
            _cts = null;
            _logger.Info("Device monitoring stopped.");
        }

        public async Task<DeviceInfo?> RefreshAsync()
        {
            DeviceInfo? device = null;

            // Prefer ADB
            var adbDevices = await _adb.GetDevicesAsync();
            if (adbDevices.Count > 0)
            {
                var first = adbDevices[0];
                device = await BuildDeviceFromAdbAsync(first.Serial, first.State);
            }
            else
            {
                // Fallback to Fastboot
                var fbDevices = await _fastboot.GetDevicesAsync();
                if (fbDevices.Count > 0)
                {
                    device = new DeviceInfo
                    {
                        SerialNumber = fbDevices[0].Serial,
                        ConnectionMode = ConnectionMode.Fastboot,
                        Status = DeviceStatus.Bootloader,
                        IsAuthorized = true
                    };
                }
            }

            // Only raise event if something meaningful changed
            if (!AreEqual(_current, device))
            {
                _current = device;
                DeviceChanged?.Invoke(this, device);
            }

            return device;
        }

        private async Task<DeviceInfo> BuildDeviceFromAdbAsync(string serial, string state)
        {
            var info = new DeviceInfo
            {
                SerialNumber = serial,
                ConnectionMode = ConnectionMode.ADB,
                Status = state.ToLower() switch
                {
                    "device" => DeviceStatus.Connected,
                    "unauthorized" => DeviceStatus.Unauthorized,
                    "offline" => DeviceStatus.Offline,
                    "recovery" => DeviceStatus.Recovery,
                    _ => DeviceStatus.Connected
                },
                IsAuthorized = state.Equals("device", StringComparison.OrdinalIgnoreCase)
            };

            if (info.IsAuthorized)
            {
                try
                {
                    info.Manufacturer = await _adb.GetPropAsync(serial, "ro.product.manufacturer");
                    info.Brand = await _adb.GetPropAsync(serial, "ro.product.brand");
                    info.Model = await _adb.GetPropAsync(serial, "ro.product.model");
                    info.Codename = await _adb.GetPropAsync(serial, "ro.product.device");
                    info.AndroidVersion = await _adb.GetPropAsync(serial, "ro.build.version.release");
                    info.BuildNumber = await _adb.GetPropAsync(serial, "ro.build.display.id");
                    info.CpuArchitecture = await _adb.GetPropAsync(serial, "ro.product.cpu.abi");
                }
                catch (Exception ex)
                {
                    _logger.Warning($"Could not read full device props: {ex.Message}");
                }
            }

            return info;
        }

        private static bool AreEqual(DeviceInfo? a, DeviceInfo? b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            return a.SerialNumber == b.SerialNumber
                   && a.Status == b.Status
                   && a.ConnectionMode == b.ConnectionMode
                   && a.Model == b.Model;
        }
    }
}
