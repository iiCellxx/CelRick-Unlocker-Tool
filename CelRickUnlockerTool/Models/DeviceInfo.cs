namespace CelRickUnlockerTool.Models
{
    public enum ConnectionMode
    {
        None,
        ADB,
        Fastboot,
        Unauthorized,
        Offline
    }

    public enum DeviceStatus
    {
        Disconnected,
        Connected,
        Unauthorized,
        Offline,
        Recovery,
        Bootloader
    }

    public class DeviceInfo
    {
        public string Manufacturer { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Codename { get; set; } = string.Empty;
        public string AndroidVersion { get; set; } = string.Empty;
        public string BuildNumber { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string CpuArchitecture { get; set; } = string.Empty;
        public string Chipset { get; set; } = string.Empty;
        public ConnectionMode ConnectionMode { get; set; } = ConnectionMode.None;
        public DeviceStatus Status { get; set; } = DeviceStatus.Disconnected;
        public string BootloaderStatus { get; set; } = string.Empty;
        public bool IsAuthorized { get; set; }
        public bool DriversOk { get; set; } = true;
        public string UsbConnectionInfo { get; set; } = string.Empty;

        public bool IsConnected => Status is DeviceStatus.Connected or DeviceStatus.Unauthorized or DeviceStatus.Recovery or DeviceStatus.Bootloader;

        public string DisplayName => string.IsNullOrWhiteSpace(Model)
            ? (string.IsNullOrWhiteSpace(Brand) ? "Unknown Device" : Brand)
            : $"{Brand} {Model}".Trim();
    }
}
