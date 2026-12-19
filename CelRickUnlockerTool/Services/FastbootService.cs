using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace CelRickUnlockerTool.Services
{
    public class FastbootService : IFastbootService
    {
        private readonly ILoggingService _logger;
        private readonly ISettingsService _settings;

        public FastbootService(ILoggingService logger, ISettingsService settings)
        {
            _logger = logger;
            _settings = settings;
        }

        public async Task<bool> IsFastbootAvailableAsync()
        {
            try
            {
                var output = await ExecuteAsync("--version");
                return output.Contains("fastboot", StringComparison.OrdinalIgnoreCase)
                       || output.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<FastbootDevice>> GetDevicesAsync()
        {
            var result = new List<FastbootDevice>();
            try
            {
                var output = await ExecuteAsync("devices");
                var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var parts = line.Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        result.Add(new FastbootDevice(parts[0], parts[1]));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to list Fastboot devices", ex);
            }
            return result;
        }

        public async Task<string> GetVariableAsync(string serial, string variable)
        {
            return await ExecuteAsync($"-s {serial} getvar {variable}");
        }

        public async Task<string> ExecuteAsync(string arguments, int timeoutMs = 20000)
        {
            var psi = new ProcessStartInfo
            {
                FileName = _settings.FastbootPath,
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
                throw new TimeoutException($"Fastboot command timed out: fastboot {arguments}");
            }

            // Fastboot often writes to stderr
            var combined = output.ToString() + error.ToString();
            return combined;
        }
    }
}
