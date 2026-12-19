namespace CelRickUnlockerTool.Services
{
    public interface ISettingsService
    {
        bool IsDarkTheme { get; set; }
        bool AutoRefreshDevices { get; set; }
        int RefreshIntervalSeconds { get; set; }
        string AdbPath { get; set; }
        string FastbootPath { get; set; }
        bool ConfirmDestructiveOperations { get; set; }
        void Load();
        void Save();
    }
}
