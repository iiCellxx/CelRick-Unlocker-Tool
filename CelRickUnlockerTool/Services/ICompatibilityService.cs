using System.Collections.Generic;
using CelRickUnlockerTool.Models;

namespace CelRickUnlockerTool.Services
{
    public interface ICompatibilityService
    {
        IReadOnlyList<DeviceProfile> GetAllProfiles();
        IReadOnlyList<DeviceProfile> GetProfilesByBrand(string brand);
        DeviceProfile? FindProfile(string brand, string model);
        IReadOnlyList<string> GetSupportedBrands();
        bool IsOperationSupported(DeviceProfile? profile, string operation);
    }
}
