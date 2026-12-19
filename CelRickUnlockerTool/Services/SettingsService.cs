using System;
using System.IO;
using Newtonsoft.Json;

namespace CelRickUnlockerTool.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly string _settingsPath;
        private SettingsData _data = new();

        public SettingsService()
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CelRickUnlockerTool");
            Directory.CreateDirectory(dir);
            _settingsPath = Path.Combine(dir, "settings.json");
            Load();
        }

        public bool IsDarkTheme
        {
            get => _data.IsDarkTheme;
            set => _data.IsDarkTheme = value;
        }

        public bool AutoRefreshDevices
        {
            get => _data.AutoRefreshDevices;
            set => _data.AutoRefreshDevices = value;
        }

        public int RefreshIntervalSeconds
        {
            get => _data.RefreshIntervalSeconds;
            set => _data.RefreshIntervalSeconds = value;
        }

        public string AdbPath
        {
            get => _data.AdbPath;
            set => _data.AdbPath = value;
        }

        public string FastbootPath
        {
            get => _data.FastbootPath;
            set => _data.FastbootPath = value;
        }

        public bool ConfirmDestructiveOperations
        {
            get => _data.ConfirmDestructiveOperations;
            set => _data.ConfirmDestructiveOperations = value;
        }

        public void Load()
        {
            try
            {
                if (File.Exists(_settingsPath))
                {
                    var json = File.ReadAllText(_settingsPath);
                    _data = JsonConvert.DeserializeObject<SettingsData>(json) ?? new SettingsData();
                }
            }
            catch
            {
                _data = new SettingsData();
            }
        }

        public void Save()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_data, Formatting.Indented);
                File.WriteAllText(_settingsPath, json);
            }
            catch
            {
                // Ignore save failures for now
            }
        }

        private class SettingsData
        {
            public bool IsDarkTheme { get; set; } = true;
            public bool AutoRefreshDevices { get; set; } = true;
            public int RefreshIntervalSeconds { get; set; } = 3;
            public string AdbPath { get; set; } = "adb";
            public string FastbootPath { get; set; } = "fastboot";
            public bool ConfirmDestructiveOperations { get; set; } = true;
        }
    }
}
