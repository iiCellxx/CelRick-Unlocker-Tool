using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.Services
{
    public class SamsungDeviceInfo
    {
        public string ConnectionMode { get; set; } = string.Empty; // ADB, MTP, Download, EDL
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string PortName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsDetected { get; set; }
    }

    public class SamsungDriverStatus
    {
        public bool SamsungUsbDriverInstalled { get; set; }
        public bool VcRedist2015Installed { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Recommendations { get; set; } = new();
    }

    public class SamsungDetectionService : ISamsungDetectionService
    {
        private readonly IAdbService _adb;
        private readonly ILoggingService _logger;

        public SamsungDetectionService(IAdbService adb, ILoggingService logger)
        {
            _adb = adb;
            _logger = logger;
        }

        public async Task<SamsungDeviceInfo> DetectSamsungDeviceAsync()
        {
            // 1. Try ADB first
            try
            {
                if (await IsSamsungAdbAvailableAsync())
                {
                    var devices = await _adb.GetDevicesAsync();
                    var samsung = devices.FirstOrDefault(d =>
                        d.Serial.ToUpper().Contains("SAMSUNG") ||
                        d.Serial.Length > 5); // ADB serials are alphanumeric

                    if (devices.Count > 0)
                    {
                        var first = devices[0];
                        return new SamsungDeviceInfo
                        {
                            ConnectionMode = "ADB",
                            Model = "Samsung Device (via ADB)",
                            SerialNumber = first.Serial,
                            Status = first.State,
                            IsDetected = true
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning($"Samsung ADB detection failed: {ex.Message}");
            }

            // 2. Try MTP via Windows Portable Devices
            var mtp = DetectSamsungViaMtp();
            if (mtp.IsDetected)
                return mtp;

            // 3. Try Download/Odin mode via COM ports
            var download = DetectSamsungViaDownloadMode();
            if (download.IsDetected)
                return download;

            // 4. Try EDL mode
            var edl = DetectSamsungViaEdl();
            if (edl.IsDetected)
                return edl;

            return new SamsungDeviceInfo
            {
                ConnectionMode = "None",
                Model = "Not detected",
                SerialNumber = string.Empty,
                Status = "No Samsung device found",
                IsDetected = false
            };
        }

        private SamsungDeviceInfo DetectSamsungViaMtp()
        {
            try
            {
                // Enumerate Windows Portable Devices (MTP/PTP)
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Caption LIKE '%Samsung%' OR Caption LIKE '%MTP%' OR Caption LIKE '%Portable Device%'");
                var results = searcher.Get();

                foreach (ManagementObject obj in results)
                {
                    var caption = obj["Caption"]?.ToString() ?? string.Empty;
                    if (caption.Contains("Samsung", StringComparison.OrdinalIgnoreCase) ||
                        caption.Contains("MTP", StringComparison.OrdinalIgnoreCase) ||
                        caption.Contains("Portable", StringComparison.OrdinalIgnoreCase))
                    {
                        return new SamsungDeviceInfo
                        {
                            ConnectionMode = "MTP",
                            Model = caption,
                            SerialNumber = obj["SerialNumber"]?.ToString() ?? string.Empty,
                            PortName = obj["DeviceID"]?.ToString() ?? string.Empty,
                            Status = "MTP device connected (enable USB debugging for ADB)",
                            IsDetected = true
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning($"Samsung MTP detection failed: {ex.Message}");
            }
            return new SamsungDeviceInfo { IsDetected = false };
        }

        private SamsungDeviceInfo DetectSamsungViaDownloadMode()
        {
            try
            {
                var ports = ListComPortsAsync().GetAwaiter().GetResult();
                foreach (var port in ports)
                {
                    if (port.Contains("Samsung", StringComparison.OrdinalIgnoreCase) ||
                        port.Contains("Odin", StringComparison.OrdinalIgnoreCase) ||
                        port.Contains("Download", StringComparison.OrdinalIgnoreCase))
                    {
                        return new SamsungDeviceInfo
                        {
                            ConnectionMode = "Download/Odin",
                            Model = "Samsung Device (Download Mode)",
                            SerialNumber = string.Empty,
                            PortName = port,
                            Status = "Device in Download/Odin mode",
                            IsDetected = true
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning($"Samsung Download mode detection failed: {ex.Message}");
            }
            return new SamsungDeviceInfo { IsDetected = false };
        }

        private SamsungDeviceInfo DetectSamsungViaEdl()
        {
            try
            {
                var ports = ListComPortsAsync().GetAwaiter().GetResult();
                foreach (var port in ports)
                {
                    if (port.Contains("9008", StringComparison.OrdinalIgnoreCase) ||
                        port.Contains("EDL", StringComparison.OrdinalIgnoreCase) ||
                        port.Contains("Qualcomm", StringComparison.OrdinalIgnoreCase))
                    {
                        return new SamsungDeviceInfo
                        {
                            ConnectionMode = "EDL 9008",
                            Model = "Samsung Device (EDL Mode)",
                            SerialNumber = string.Empty,
                            PortName = port,
                            Status = "Device in EDL emergency download mode",
                            IsDetected = true
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning($"Samsung EDL detection failed: {ex.Message}");
            }
            return new SamsungDeviceInfo { IsDetected = false };
        }

        public async Task<List<string>> ListComPortsAsync()
        {
            var ports = new List<string>();
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_SerialPort");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var name = obj["Name"]?.ToString() ?? string.Empty;
                    var deviceId = obj["DeviceID"]?.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(name))
                        ports.Add($"{deviceId} - {name}");
                }
            }
            catch (Exception ex)
            {
                _logger.Warning($"COM port enumeration failed: {ex.Message}");
            }
            return ports;
        }

        public async Task<bool> IsSamsungAdbAvailableAsync()
        {
            try
            {
                var output = await _adb.ExecuteAsync("devices");
                return output.Contains("List of devices", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public Task<SamsungDriverStatus> CheckSamsungDriversAsync()
        {
            var status = new SamsungDriverStatus();

            // Check for Samsung USB driver via registry
            status.SamsungUsbDriverInstalled = CheckSamsungDriverRegistry();
            status.VcRedist2015Installed = CheckVcRedist2015();

            var recs = new List<string>();
            if (!status.SamsungUsbDriverInstalled)
            {
                recs.Add("Install Samsung USB Driver for Windows");
                recs.Add("Download from: https://developer.samsung.com/android-usb-driver");
            }
            if (!status.VcRedist2015Installed)
            {
                recs.Add("Install Microsoft Visual C++ 2015 Redistributable");
            }
            if (recs.Count == 0)
            {
                status.Message = "Samsung USB driver and VC++ 2015 appear to be installed.";
            }
            else
            {
                status.Message = "Missing required components for Samsung detection.";
            }
            status.Recommendations = recs;

            return Task.FromResult(status);
        }

        private bool CheckSamsungDriverRegistry()
        {
            try
            {
                using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Services\ssudbus");
                return key != null;
            }
            catch
            {
                return false;
            }
        }

        private bool CheckVcRedist2015()
        {
            try
            {
                using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\WOW6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\x64");
                if (key != null) return true;
                using var key2 = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64");
                return key2 != null;
            }
            catch
            {
                return false;
            }
        }
    }
}
