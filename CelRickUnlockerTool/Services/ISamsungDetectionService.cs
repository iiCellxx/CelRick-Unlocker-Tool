using System.Collections.Generic;
using System.Threading.Tasks;

namespace CelRickUnlockerTool.Services
{
    public interface ISamsungDetectionService
    {
        Task<SamsungDeviceInfo> DetectSamsungDeviceAsync();
        Task<SamsungDriverStatus> CheckSamsungDriversAsync();
        Task<List<string>> ListComPortsAsync();
        Task<bool> IsSamsungAdbAvailableAsync();
    }
}
