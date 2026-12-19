using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class AdbToolsViewModel : ObservableObject
    {
        private readonly IAdbService _adb;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _availabilityText = "ADB: checking...";

        [ObservableProperty]
        private string _commandInput = "devices";

        [ObservableProperty]
        private string _outputText = string.Empty;

        public ObservableCollection<string> Devices { get; } = new();

        public AdbToolsViewModel(IAdbService adb, ILoggingService logger)
        {
            _adb = adb;
            _logger = logger;
        }

        [RelayCommand]
        private async Task CheckAdbAsync()
        {
            try
            {
                var ok = await _adb.IsAdbAvailableAsync();
                AvailabilityText = ok ? "ADB: available" : "ADB: not found";
                AppendOutput(ok ? "ADB is available on PATH." : "ADB not found. Install Android platform-tools and add to PATH.");
            }
            catch (Exception ex)
            {
                AvailabilityText = "ADB: error";
                AppendOutput($"Error checking ADB: {ex.Message}");
                _logger.Error("ADB availability check failed", ex);
            }
        }

        [RelayCommand]
        private async Task ListDevicesAsync()
        {
            Devices.Clear();
            try
            {
                var devices = await _adb.GetDevicesAsync();
                if (devices.Count == 0)
                {
                    AppendOutput("No ADB devices detected.");
                    return;
                }
                foreach (var d in devices)
                {
                    Devices.Add($"{d.Serial}\t{d.State}");
                }
                AppendOutput($"Found {devices.Count} ADB device(s).");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error listing devices: {ex.Message}");
                _logger.Error("ADB list devices failed", ex);
            }
        }

        [RelayCommand]
        private async Task RunCommandAsync()
        {
            if (string.IsNullOrWhiteSpace(CommandInput))
                return;

            var args = CommandInput.Trim();
            AppendOutput($"adb {args}");

            var lower = args.ToLowerInvariant();
            if (lower.Contains("reboot") || lower.Contains("wipe") || lower.Contains("erase") || lower.Contains("format"))
            {
                var confirm = MessageBox.Show(
                    $"This command may be destructive:\n\nadb {args}\n\nContinue?",
                    "Confirm ADB Command",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);
                if (confirm != MessageBoxResult.Yes)
                {
                    AppendOutput("Command cancelled by user.");
                    return;
                }
            }

            try
            {
                var result = await _adb.ExecuteAsync(args);
                AppendOutput(string.IsNullOrWhiteSpace(result) ? "(no output)" : result);
            }
            catch (Exception ex)
            {
                AppendOutput($"Error: {ex.Message}");
                _logger.Error($"ADB command failed: adb {args}", ex);
            }
        }

        private void AppendOutput(string text)
        {
            OutputText += (string.IsNullOrEmpty(OutputText) ? "" : Environment.NewLine) + text;
        }
    }
}
