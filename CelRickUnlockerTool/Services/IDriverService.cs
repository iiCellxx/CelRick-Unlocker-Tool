using System.Collections.Generic;
using System.Threading.Tasks;

namespace CelRickUnlockerTool.Services
{
    public class DriverStatus
    {
        public bool AdbDriverPresent { get; set; }
        public bool FastbootDriverPresent { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Recommendations { get; set; } = new();
    }

    public interface IDriverService
    {
        Task<DriverStatus> CheckDriversAsync();
        List<(string Name, string Url, string Notes)> GetOfficialDriverSources();
    }
}
