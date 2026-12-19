using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public class BrandToolOption
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public ICommand Command { get; set; } = null!;
        public bool IsAvailable { get; set; }
        public string StyleKey { get; set; } = "SecondaryButton";
    }

    public partial class BrandToolsViewModel : ObservableObject
    {
        private readonly ICompatibilityService _compatibilityService;
        private readonly IDeviceDetectionService _deviceService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _brand = string.Empty;

        [ObservableProperty]
        private string _brandInfo = string.Empty;

        [ObservableProperty]
        private ObservableCollection<BrandToolOption> _tools = new();

        [ObservableProperty]
        private bool _hasProfiles;

        [ObservableProperty]
        private bool _noProfiles;

        [ObservableProperty]
        private string _noDataMessage = string.Empty;

        public BrandToolsViewModel(
            ICompatibilityService compatibilityService,
            IDeviceDetectionService deviceService,
            ILoggingService logger)
        {
            _compatibilityService = compatibilityService;
            _deviceService = deviceService;
            _logger = logger;
        }

        public void SetBrand(string brand)
        {
            Brand = brand;
            LoadBrandTools();
        }

        private void LoadBrandTools()
        {
            Tools.Clear();

            var profiles = _compatibilityService.GetProfilesByBrand(Brand);
            HasProfiles = profiles.Count > 0;
            NoProfiles = profiles.Count == 0;

            if (!HasProfiles)
            {
                NoDataMessage = $"No verified profiles for {Brand}. Use generic Android tools.";
                BuildGenericTools();
                return;
            }

            var firstProfile = profiles.First();
            var models = string.Join(", ", profiles.Select(p => p.Model).Distinct().Take(5));
            if (profiles.Count > 5)
                models += $" (+{profiles.Count - 5} more)";
            BrandInfo = $"{Brand} — {models}\nVerified profiles: {profiles.Count}";

            // Determine available operations from profiles
            bool supportsAdbReset = profiles.Any(p => p.SupportsAdbReset);
            bool supportsFastbootReset = profiles.Any(p => p.SupportsFastbootReset);
            bool supportsFactoryResetGuidance = profiles.Any(p =>
                p.SupportedOperations.Contains("FactoryResetGuidance", StringComparer.OrdinalIgnoreCase));
            bool supportsDeviceInfo = profiles.Any(p =>
                p.SupportedOperations.Contains("DeviceInfo", StringComparer.OrdinalIgnoreCase));
            bool supportsAdbShell = profiles.Any(p =>
                p.SupportedOperations.Contains("AdbShell", StringComparer.OrdinalIgnoreCase));
            bool supportsFastbootInfo = profiles.Any(p =>
                p.SupportedOperations.Contains("FastbootInfo", StringComparer.OrdinalIgnoreCase));

            // Build tool options
            AddTool("Device Information", "Read manufacturer, model, Android version, serial, and more.",
                "DeviceInfo", supportsDeviceInfo, "SecondaryButton", () => NavigateToDeviceInfo());

            AddTool("ADB Tools", "Device detection, shell commands, and authorized diagnostics.",
                "AdbTools", supportsAdbShell, "PrimaryButton", () => NavigateToAdb());

            AddTool("Fastboot Tools", "Bootloader diagnostics, device info, and authorized commands.",
                "FastbootTools", supportsFastbootInfo, "PrimaryButton", () => NavigateToFastboot());

            if (supportsAdbReset || supportsFactoryResetGuidance)
            {
                AddTool("Hard Reset / Factory Reset", "Authorized factory reset with double confirmation.",
                    "HardReset", supportsAdbReset, "DangerButton", () => NavigateToHardReset());
            }

            if (supportsFactoryResetGuidance)
            {
                AddTool("FRP Management", "Official account recovery guidance only. No unauthorized bypass.",
                    "FrpManagement", true, "SecondaryButton", () => NavigateToFrp());
            }

            AddTool("Driver Management", "Check ADB/Fastboot driver status and official sources.",
                "DriverManagement", true, "SecondaryButton", () => NavigateToDrivers());

            AddTool("Device Compatibility", $"View all verified {Brand} model profiles.",
                "Compatibility", true, "SecondaryButton", () => NavigateToCompatibility());
        }

        private void AddTool(string name, string description, string operationKey,
            bool isAvailable, string styleKey, Action navigateAction)
        {
            Tools.Add(new BrandToolOption
            {
                Name = name,
                Description = description,
                IsAvailable = isAvailable,
                StyleKey = styleKey,
                Command = new RelayCommand(() =>
                {
                    if (!isAvailable)
                    {
                        MessageBox.Show(
                            $"{name} is not verified as compatible for {Brand} devices.",
                            "Not Available",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                        return;
                    }
                    navigateAction();
                })
            });
        }

        private void BuildGenericTools()
        {
            HasProfiles = false;
            NoProfiles = true;
            AddTool("Device Information", "Read device information via ADB.", "DeviceInfo", true, "SecondaryButton", () => NavigateToDeviceInfo());
            AddTool("ADB Tools", "ADB detection and command console.", "AdbTools", true, "PrimaryButton", () => NavigateToAdb());
            AddTool("Fastboot Tools", "Fastboot detection and command console.", "FastbootTools", true, "PrimaryButton", () => NavigateToFastboot());
            AddTool("Hard Reset / Factory Reset", "Factory reset with confirmation (generic).", "HardReset", false, "DangerButton", () => NavigateToHardReset());
            AddTool("FRP Management", "Official account recovery guidance.", "FrpManagement", true, "SecondaryButton", () => NavigateToFrp());
            AddTool("Driver Management", "Check ADB/Fastboot driver status.", "DriverManagement", true, "SecondaryButton", () => NavigateToDrivers());
            AddTool("Device Compatibility", "View all verified model profiles.", "Compatibility", true, "SecondaryButton", () => NavigateToCompatibility());
        }

        // Navigation actions - set by MainViewModel
        public Action? NavigateToDeviceInfoAction { get; set; }
        public Action? NavigateToAdbAction { get; set; }
        public Action? NavigateToFastbootAction { get; set; }
        public Action? NavigateToHardResetAction { get; set; }
        public Action? NavigateToFrpAction { get; set; }
        public Action? NavigateToDriversAction { get; set; }
        public Action? NavigateToCompatibilityAction { get; set; }

        private void NavigateToDeviceInfo() => NavigateToDeviceInfoAction?.Invoke();
        private void NavigateToAdb() => NavigateToAdbAction?.Invoke();
        private void NavigateToFastboot() => NavigateToFastbootAction?.Invoke();
        private void NavigateToHardReset() => NavigateToHardResetAction?.Invoke();
        private void NavigateToFrp() => NavigateToFrpAction?.Invoke();
        private void NavigateToDrivers() => NavigateToDriversAction?.Invoke();
        private void NavigateToCompatibility() => NavigateToCompatibilityAction?.Invoke();
    }
}
