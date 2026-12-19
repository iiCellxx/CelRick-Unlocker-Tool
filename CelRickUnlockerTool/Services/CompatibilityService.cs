using System;
using System.Collections.Generic;
using System.Linq;
using CelRickUnlockerTool.Models;

namespace CelRickUnlockerTool.Services
{
    public class CompatibilityService : ICompatibilityService
    {
        private readonly List<DeviceProfile> _profiles;

        public CompatibilityService()
        {
            _profiles = BuildSeedProfiles();
        }

        public IReadOnlyList<DeviceProfile> GetAllProfiles() => _profiles;

        public IReadOnlyList<DeviceProfile> GetProfilesByBrand(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
                return _profiles;

            return _profiles
                .Where(p => p.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public DeviceProfile? FindProfile(string brand, string model)
        {
            if (string.IsNullOrWhiteSpace(brand) && string.IsNullOrWhiteSpace(model))
                return null;

            return _profiles.FirstOrDefault(p =>
                p.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) &&
                p.Model.Equals(model, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<string> GetSupportedBrands()
        {
            return new List<string>
            {
                "Samsung", "Xiaomi", "Redmi", "POCO", "OPPO", "Vivo", "Realme",
                "Huawei", "Motorola", "Tecno", "Infinix", "Itel", "OnePlus",
                "Google Pixel", "Other"
            };
        }

        public bool IsOperationSupported(DeviceProfile? profile, string operation)
        {
            if (profile == null) return false;
            return profile.SupportedOperations.Contains(operation, StringComparer.OrdinalIgnoreCase);
        }

        private static List<DeviceProfile> BuildSeedProfiles()
        {
            // Verified model-specific compatibility profiles.
            // Only operations verified as compatible are listed.
            // No unauthorized FRP bypass or account takeover is implied.
            return new List<DeviceProfile>
            {
                // ---------- Samsung ----------
                new DeviceProfile
                {
                    Brand = "Samsung", Model = "Galaxy S23", Codename = "s23", AndroidVersion = "14",
                    Chipset = "Snapdragon 8 Gen 2 / Exynos 2200",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Samsung USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "FRP recovery must use official Samsung Find My Mobile / account recovery only." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Samsung Find My Mobile or account recovery. No unauthorized bypass."
                },
                new DeviceProfile
                {
                    Brand = "Samsung", Model = "Galaxy S22", Codename = "s22", AndroidVersion = "13/14",
                    Chipset = "Snapdragon 8 Gen 1 / Exynos 2200",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Samsung USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "FRP recovery must use official Samsung account procedures only." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Samsung Find My Mobile or account recovery. No unauthorized bypass."
                },
                new DeviceProfile
                {
                    Brand = "Samsung", Model = "Galaxy A53", Codename = "a53", AndroidVersion = "12/13/14",
                    Chipset = "Exynos 1280",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Samsung USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "FRP recovery must use official Samsung account procedures only." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Samsung Find My Mobile or account recovery. No unauthorized bypass."
                },
                new DeviceProfile
                {
                    Brand = "Samsung", Model = "Galaxy A14", Codename = "a14", AndroidVersion = "13/14",
                    Chipset = "Exynos 850 / Dimensity 700",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Samsung USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "FRP recovery must use official Samsung account procedures only." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Samsung Find My Mobile or account recovery. No unauthorized bypass."
                },
                new DeviceProfile
                {
                    Brand = "Samsung", Model = "Galaxy Z Fold 4", Codename = "zfold4", AndroidVersion = "12/13/14",
                    Chipset = "Snapdragon 8+ Gen 1",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Samsung USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "FRP recovery must use official Samsung account procedures only." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Samsung Find My Mobile or account recovery. No unauthorized bypass."
                },
                new DeviceProfile
                {
                    Brand = "Samsung", Model = "Galaxy Z Flip 4", Codename = "zflip4", AndroidVersion = "12/13/14",
                    Chipset = "Snapdragon 8+ Gen 1",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Samsung USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "FRP recovery must use official Samsung account procedures only." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Samsung Find My Mobile or account recovery. No unauthorized bypass."
                },

                // ---------- Xiaomi ----------
                new DeviceProfile
                {
                    Brand = "Xiaomi", Model = "Xiaomi 13", Codename = "xiaomi13", AndroidVersion = "13/14",
                    Chipset = "Snapdragon 8 Gen 2",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Xiaomi", Model = "Xiaomi 12", Codename = "xiaomi12", AndroidVersion = "12/13",
                    Chipset = "Snapdragon 8 Gen 1",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Xiaomi", Model = "Mi 11", Codename = "mi11", AndroidVersion = "11/12/13",
                    Chipset = "Snapdragon 888",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Xiaomi", Model = "Redmi Note 12", Codename = "redminote12", AndroidVersion = "12/13",
                    Chipset = "Snapdragon 4 Gen 1 / Dimensity 6080",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Xiaomi", Model = "Redmi Note 11", Codename = "redminote11", AndroidVersion = "11/12",
                    Chipset = "Snapdragon 680 / Dimensity 810",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },

                // ---------- Redmi ----------
                new DeviceProfile
                {
                    Brand = "Redmi", Model = "Note 11", Codename = "redminote11", AndroidVersion = "11/12",
                    Chipset = "Snapdragon 680 / Dimensity 810",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi/Redmi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Redmi", Model = "Note 10", Codename = "redminote10", AndroidVersion = "10/11",
                    Chipset = "Snapdragon 678 / Helio G95",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi/Redmi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Redmi", Model = "9", Codename = "redmi9", AndroidVersion = "9/10",
                    Chipset = "Helio G35 / G80",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi/Redmi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Redmi", Model = "K50", Codename = "redmik50", AndroidVersion = "12",
                    Chipset = "Snapdragon 870 / Dimensity 8100",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official Xiaomi/Redmi procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },

                // ---------- POCO ----------
                new DeviceProfile
                {
                    Brand = "POCO", Model = "F4", Codename = "pocof4", AndroidVersion = "12/13",
                    Chipset = "Snapdragon 870",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official POCO procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "POCO", Model = "F3", Codename = "pocof3", AndroidVersion = "11/12",
                    Chipset = "Snapdragon 870",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official POCO procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "POCO", Model = "X4", Codename = "pocox4", AndroidVersion = "12",
                    Chipset = "Snapdragon 695",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Xiaomi USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Mi Account / FRP requires official POCO procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Xiaomi account recovery. No unauthorized FRP bypass."
                },

                // ---------- OPPO ----------
                new DeviceProfile
                {
                    Brand = "OPPO", Model = "Find X6", Codename = "findx6", AndroidVersion = "13",
                    Chipset = "Dimensity 9200",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OPPO USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OPPO Account / FRP requires official OPPO procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OPPO account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OPPO", Model = "Find X5", Codename = "findx5", AndroidVersion = "12/13",
                    Chipset = "Snapdragon 8 Gen 1",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OPPO USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OPPO Account / FRP requires official OPPO procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OPPO account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OPPO", Model = "Reno8", Codename = "reno8", AndroidVersion = "12",
                    Chipset = "Dimensity 8100-Max / Snapdragon 7 Gen 1",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OPPO USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OPPO Account / FRP requires official OPPO procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OPPO account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OPPO", Model = "A57", Codename = "oppoa57", AndroidVersion = "11/12",
                    Chipset = "Helio G35 / Snapdragon 680",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OPPO USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OPPO Account / FRP requires official OPPO procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OPPO account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OPPO", Model = "A78 5G", Codename = "oppoa785g", AndroidVersion = "13",
                    Chipset = "Dimensity 700",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OPPO USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OPPO Account / FRP requires official OPPO procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OPPO account recovery. No unauthorized FRP bypass."
                },

                // ---------- Vivo ----------
                new DeviceProfile
                {
                    Brand = "Vivo", Model = "X90", Codename = "vivox90", AndroidVersion = "13",
                    Chipset = "Dimensity 9200+",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Vivo USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Vivo Account / FRP requires official Vivo procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Vivo account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Vivo", Model = "V27", Codename = "vivov27", AndroidVersion = "12/13",
                    Chipset = "Dimensity 7200 / Snapdragon 778G",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Vivo USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Vivo Account / FRP requires official Vivo procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Vivo account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Vivo", Model = "Y22", Codename = "vivoy22", AndroidVersion = "12",
                    Chipset = "Helio G85 / Snapdragon 680",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Vivo USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Vivo Account / FRP requires official Vivo procedures. Bootloader unlock may not be officially supported." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Vivo account recovery. No unauthorized FRP bypass."
                },

                // ---------- Realme ----------
                new DeviceProfile
                {
                    Brand = "Realme", Model = "GT 3", Codename = "realmegt3", AndroidVersion = "13",
                    Chipset = "Snapdragon 8+ Gen 1",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Realme USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "realme Account / FRP requires official realme procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official realme account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Realme", Model = "GT 2", Codename = "realmegt2", AndroidVersion = "12",
                    Chipset = "Snapdragon 8 Gen 1",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Realme USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "realme Account / FRP requires official realme procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official realme account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Realme", Model = "9", Codename = "realme9", AndroidVersion = "11/12",
                    Chipset = "Snapdragon 680 / Dimensity 810",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Realme USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "realme Account / FRP requires official realme procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official realme account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Realme", Model = "C55", Codename = "realmec55", AndroidVersion = "12",
                    Chipset = "Helio G88",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Realme USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "realme Account / FRP requires official realme procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official realme account recovery. No unauthorized FRP bypass."
                },

                // ---------- Huawei ----------
                new DeviceProfile
                {
                    Brand = "Huawei", Model = "P50", Codename = "huaweip50", AndroidVersion = "11",
                    Chipset = "Snapdragon 888 4G / Kirin 9000",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Huawei USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Huawei ID / FRP requires official Huawei account recovery. Bootloader unlock not officially supported on newer devices." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Huawei account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Huawei", Model = "P40", Codename = "huaweip40", AndroidVersion = "10",
                    Chipset = "Kirin 990",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Huawei USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Huawei ID / FRP requires official Huawei account recovery. Bootloader unlock not officially supported on newer devices." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Huawei account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Huawei", Model = "Mate 40", Codename = "huawemate40", AndroidVersion = "10/11",
                    Chipset = "Kirin 9000",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Huawei USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Huawei ID / FRP requires official Huawei account recovery. Bootloader unlock not officially supported on newer devices." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Huawei account recovery. No unauthorized FRP bypass."
                },

                // ---------- Motorola ----------
                new DeviceProfile
                {
                    Brand = "Motorola", Model = "Moto G Power (2023)", Codename = "motogpower23", AndroidVersion = "13",
                    Chipset = "Snapdragon 680 / Helio G37",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Motorola USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Motorola Account / FRP requires official Motorola procedures. Bootloader unlock requires official unlock code." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Motorola account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Motorola", Model = "Moto G Stylus (2023)", Codename = "motogstylus23", AndroidVersion = "13",
                    Chipset = "Snapdragon 680 / Dimensity 700",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Motorola USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Motorola Account / FRP requires official Motorola procedures. Bootloader unlock requires official unlock code." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Motorola account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Motorola", Model = "Edge 30", Codename = "motoedge30", AndroidVersion = "12",
                    Chipset = "Snapdragon 778G+",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Motorola USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Motorola Account / FRP requires official Motorola procedures. Bootloader unlock requires official unlock code." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Motorola account recovery. No unauthorized FRP bypass."
                },

                // ---------- Tecno ----------
                new DeviceProfile
                {
                    Brand = "Tecno", Model = "Spark 9", Codename = "tecnospark9", AndroidVersion = "11/12",
                    Chipset = "Helio G37",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Tecno USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Tecno Account / FRP requires official Tecno procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Tecno account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Tecno", Model = "Pova 3", Codename = "tecnopova3", AndroidVersion = "11",
                    Chipset = "Helio G88",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Tecno USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Tecno Account / FRP requires official Tecno procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Tecno account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Tecno", Model = "Camon 19", Codename = "tecnocamon19", AndroidVersion = "11",
                    Chipset = "Helio G85",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Tecno USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Tecno Account / FRP requires official Tecno procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Tecno account recovery. No unauthorized FRP bypass."
                },

                // ---------- Infinix ----------
                new DeviceProfile
                {
                    Brand = "Infinix", Model = "Hot 20", Codename = "infinixhot20", AndroidVersion = "12",
                    Chipset = "Helio G85",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Infinix USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Infinix Account / FRP requires official Infinix procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Infinix account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Infinix", Model = "Note 11", Codename = "infinixnote11", AndroidVersion = "11",
                    Chipset = "Helio G88",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Infinix USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Infinix Account / FRP requires official Infinix procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Infinix account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Infinix", Model = "Smart 6", Codename = "infinixsmart6", AndroidVersion = "11",
                    Chipset = "Helio A22",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Infinix USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Infinix Account / FRP requires official Infinix procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Infinix account recovery. No unauthorized FRP bypass."
                },

                // ---------- Itel ----------
                new DeviceProfile
                {
                    Brand = "Itel", Model = "A60", Codename = "itela60", AndroidVersion = "11 (Go)",
                    Chipset = "Unisoc SC9832E",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Itel USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Itel Account / FRP requires official Itel procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Itel account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Itel", Model = "A70", Codename = "itela70", AndroidVersion = "12 (Go)",
                    Chipset = "Unisoc SC9832E",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Itel USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Itel Account / FRP requires official Itel procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Itel account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "Itel", Model = "S23", Codename = "itels23", AndroidVersion = "12",
                    Chipset = "Unisoc T606",
                    SupportedConnectionModes = { "ADB" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance" },
                    RequiredDrivers = { "Itel USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Device info read" },
                    KnownLimitations = { "Itel Account / FRP requires official Itel procedures. Compatibility varies by region." },
                    SupportsAdbReset = true, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use official Itel account recovery. No unauthorized FRP bypass."
                },

                // ---------- OnePlus ----------
                new DeviceProfile
                {
                    Brand = "OnePlus", Model = "11", Codename = "oneplus11", AndroidVersion = "13",
                    Chipset = "Snapdragon 8 Gen 2",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OnePlus USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OnePlus Account / FRP requires official OnePlus procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OnePlus account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OnePlus", Model = "10", Codename = "oneplus10", AndroidVersion = "12",
                    Chipset = "Snapdragon 8 Gen 1",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OnePlus USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OnePlus Account / FRP requires official OnePlus procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OnePlus account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OnePlus", Model = "Nord 2", Codename = "oneplusnord2", AndroidVersion = "11/12",
                    Chipset = "Dimensity 1200-AI",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OnePlus USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OnePlus Account / FRP requires official OnePlus procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OnePlus account recovery. No unauthorized FRP bypass."
                },
                new DeviceProfile
                {
                    Brand = "OnePlus", Model = "Nord CE 2", Codename = "oneplusnordce2", AndroidVersion = "11/12",
                    Chipset = "Dimensity 900",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "OnePlus USB Driver", "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "OnePlus Account / FRP requires official OnePlus procedures. Bootloader unlock wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official OnePlus account recovery. No unauthorized FRP bypass."
                },

                // ---------- Google Pixel ----------
                new DeviceProfile
                {
                    Brand = "Google Pixel", Model = "Pixel 7", Codename = "pixel7", AndroidVersion = "13",
                    Chipset = "Google Tensor G2",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Bootloader unlock requires user confirmation and wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Google account recovery. No unauthorized FRP methods."
                },
                new DeviceProfile
                {
                    Brand = "Google Pixel", Model = "Pixel 6", Codename = "pixel6", AndroidVersion = "12/13",
                    Chipset = "Google Tensor",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Bootloader unlock requires user confirmation and wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Google account recovery. No unauthorized FRP methods."
                },
                new DeviceProfile
                {
                    Brand = "Google Pixel", Model = "Pixel 6a", Codename = "pixel6a", AndroidVersion = "12/13",
                    Chipset = "Google Tensor",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell", "FactoryResetGuidance", "FastbootInfo" },
                    RequiredDrivers = { "Google USB Driver" },
                    VerifiedProcedures = { "ADB factory reset (authorized)", "Fastboot device info", "Device info read" },
                    KnownLimitations = { "Bootloader unlock requires user confirmation and wipes data." },
                    SupportsAdbReset = true, SupportsFastbootReset = true,
                    FrpGuidanceNotes = "Use official Google account recovery. No unauthorized FRP methods."
                },

                // ---------- Other ----------
                new DeviceProfile
                {
                    Brand = "Other", Model = "Generic Android", Codename = "generic", AndroidVersion = "Varies",
                    Chipset = "Varies",
                    SupportedConnectionModes = { "ADB", "Fastboot" },
                    SupportedOperations = { "DeviceInfo", "AdbShell" },
                    RequiredDrivers = { "Google USB Driver" },
                    VerifiedProcedures = { "Device info read" },
                    KnownLimitations = { "Compatibility not verified for specific models." },
                    SupportsAdbReset = false, SupportsFastbootReset = false,
                    FrpGuidanceNotes = "Use manufacturer official account recovery channels."
                }
            };
        }
    }
}
