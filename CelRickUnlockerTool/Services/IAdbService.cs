using System.Collections.Generic;
using System.Threading.Tasks;

namespace CelRickUnlockerTool.Services
{
    public record AdbDevice(string Serial, string State);

    public interface IAdbService
    {
        Task<bool> IsAdbAvailableAsync();
        Task<List<AdbDevice>> GetDevicesAsync();
        Task<string> GetPropAsync(string serial, string property);
        Task<string> ExecuteAsync(string arguments, int timeoutMs = 15000);
        Task<string> ExecuteOnDeviceAsync(string serial, string command, int timeoutMs = 15000);
    }
}
