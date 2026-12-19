using System.Collections.Generic;
using System.Threading.Tasks;

namespace CelRickUnlockerTool.Services
{
    public record FastbootDevice(string Serial, string State);

    public interface IFastbootService
    {
        Task<bool> IsFastbootAvailableAsync();
        Task<List<FastbootDevice>> GetDevicesAsync();
        Task<string> ExecuteAsync(string arguments, int timeoutMs = 20000);
        Task<string> GetVariableAsync(string serial, string variable);
    }
}
