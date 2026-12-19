using System;
using System.Threading.Tasks;
using CelRickUnlockerTool.Models;

namespace CelRickUnlockerTool.Services
{
    public interface IDeviceDetectionService
    {
        event EventHandler<DeviceInfo?>? DeviceChanged;
        DeviceInfo? CurrentDevice { get; }
        bool IsMonitoring { get; }
        Task StartMonitoringAsync();
        void StopMonitoring();
        Task<DeviceInfo?> RefreshAsync();
    }
}
