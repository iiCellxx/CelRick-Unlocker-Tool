using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.Services
{
    public class AdbService : IAdbService
    {
        private readonly ILoggingService _logger;
        private readonly ISettingsService _settings;

        public AdbService(ILoggingService logger, ISettingsService settings)
        {
            _logger = logger;
            _settings = settings;
        }

        public async Task<bool> IsAdbAvailableAsync()
        {
            try
            {
                var output = await ExecuteAsync("version");
                return output.Contains("Android Debug Bridge", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<AdbDevice>> GetDevicesAsync()
        {
            var result = new List<AdbDevice>();
            try
            {
                var output = await ExecuteAsync("devices");
                var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.StartsWith("List of devices") || string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        result.Add(new AdbDevice(parts[0], parts[1]));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to list ADB devices", ex);
            }
            return result;
        }

        public async Task<string> GetPropAsync(string serial, string property)
        {
            var output = await ExecuteOnDeviceAsync(serial, $"getprop {property}");
            return output.Trim();
        }

        public Task<string> ExecuteOnDeviceAsync(string serial, string command, int timeoutMs = 15000)
        {
            return ExecuteAsync($"-s {serial} shell {command}", timeoutMs);
        }

        public async Task<string> ExecuteAsync(string arguments, int timeoutMs = 15000)
        {
            var psi = new ProcessStartInfo
            {
                FileName = _settings.AdbPath,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            var output = new StringBuilder();
            var error = new StringBuilder();

            process.OutputDataReceived += (_, e) => { if (e.Data != null) output.AppendLine(e.Data); };
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) error.AppendLine(e.Data); };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            var completed = await Task.Run(() => process.WaitForExit(timeoutMs));
            if (!completed)
            {
                try { process.Kill(true); } catch { }
                throw new TimeoutException($"ADB command timed out: adb {arguments}");
            }

            var err = error.ToString().Trim();
            if (!string.IsNullOrEmpty(err) && process.ExitCode != 0)
            {
                _logger.Warning($"ADB stderr: {err}");
            }

            return output.ToString();
        }
    }
}
