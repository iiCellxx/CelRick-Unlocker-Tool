using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class FastbootToolsViewModel : ObservableObject
    {
        private readonly IFastbootService _fastboot;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _availabilityText = "Fastboot: checking...";

        [ObservableProperty]
        private string _commandInput = "devices";

        [ObservableProperty]
        private string _outputText = string.Empty;

        public ObservableCollection<string> Devices { get; } = new();

        public FastbootToolsViewModel(IFastbootService fastboot, ILoggingService logger)
        {
            _fastboot = fastboot;
            _logger = logger;
        }

        [RelayCommand]
        private async Task CheckFastbootAsync()
        {
            try
            {
                var ok = await _fastboot.IsFastbootAvailableAsync();
                AvailabilityText = ok ? "Fastboot: available" : "Fastboot: not found";
                AppendOutput(ok ? "Fastboot is available on PATH." : "Fastboot not found. Install Android platform-tools and add to PATH.");
            }
            catch (Exception ex)
            {
                AvailabilityText = "Fastboot: error";
                AppendOutput($"Error checking Fastboot: {ex.Message}");
                _logger.Error("Fastboot availability check failed", ex);
            }
        }

        [RelayCommand]
        private async Task ListDevicesAsync()
        {
            Devices.Clear();
            try
            {
                var devices = await _fastboot.GetDevicesAsync();
                if (devices.Count == 0)
                {
                    AppendOutput("No Fastboot devices detected.");
                    return;
                }
                foreach (var d in devices)
                {
                    Devices.Add($"{d.Serial}\t{d.State}");
                }
                AppendOutput($"Found {devices.Count} Fastboot device(s).");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error listing devices: {ex.Message}");
                _logger.Error("Fastboot list devices failed", ex);
            }
        }

        [RelayCommand]
        private async Task RunCommandAsync()
        {
            if (string.IsNullOrWhiteSpace(CommandInput))
                return;

            var args = CommandInput.Trim();
            AppendOutput($"fastboot {args}");

            var lower = args.ToLowerInvariant();
            if (lower.Contains("flash") || lower.Contains("erase") || lower.Contains("unlock") || lower.Contains("format"))
            {
                var confirm = MessageBox.Show(
                    "This command can modify the device bootloader/partitions and may void warranty or wipe data.\n\n" +
                    $"Command: fastboot {args}\n\n" +
                    "Only continue if you own the device, understand the risks, and have verified compatibility.\n\nContinue?",
                    "Confirm Dangerous Fastboot Command",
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
                var result = await _fastboot.ExecuteAsync(args);
                AppendOutput(string.IsNullOrWhiteSpace(result) ? "(no output)" : result);
            }
            catch (Exception ex)
            {
                AppendOutput($"Error: {ex.Message}");
                _logger.Error($"Fastboot command failed: fastboot {args}", ex);
            }
        }

        private void AppendOutput(string text)
        {
            OutputText += (string.IsNullOrEmpty(OutputText) ? "" : Environment.NewLine) + text;
        }
    }
}
