using System.Collections.Generic;
using System.Threading.Tasks;

namespace CelRickUnlockerTool.Services
{
    public class DriverService : IDriverService
    {
        private readonly ILoggingService _logger;
        private readonly IAdbService _adb;
        private readonly IFastbootService _fastboot;

        public DriverService(ILoggingService logger, IAdbService adb, IFastbootService fastboot)
        {
            _logger = logger;
            _adb = adb;
            _fastboot = fastboot;
        }

        public async Task<DriverStatus> CheckDriversAsync()
        {
            var status = new DriverStatus();

            status.AdbDriverPresent = await _adb.IsAdbAvailableAsync();
            status.FastbootDriverPresent = await _fastboot.IsFastbootAvailableAsync();

            if (status.AdbDriverPresent && status.FastbootDriverPresent)
            {
                status.Message = "ADB and Fastboot appear to be available.";
            }
            else if (!status.AdbDriverPresent && !status.FastbootDriverPresent)
            {
                status.Message = "Neither ADB nor Fastboot was detected on PATH.";
                status.Recommendations.Add("Install Google USB Driver or platform-tools.");
                status.Recommendations.Add("Add platform-tools folder to system PATH.");
                status.Recommendations.Add("Restart the application after installing.");
            }
            else if (!status.AdbDriverPresent)
            {
                status.Message = "ADB not found. Fastboot appears available.";
                status.Recommendations.Add("Install Android platform-tools and ensure 'adb' is on PATH.");
            }
            else
            {
                status.Message = "Fastboot not found. ADB appears available.";
                status.Recommendations.Add("Install Android platform-tools and ensure 'fastboot' is on PATH.");
            }

            return status;
        }

        public List<(string Name, string Url, string Notes)> GetOfficialDriverSources()
        {
            return new List<(string, string, string)>
            {
                ("Google USB Driver", "https://developer.android.com/studio/run/win-usb", "Official Google USB driver for Windows"),
                ("Android Platform Tools", "https://developer.android.com/tools/releases/platform-tools", "Contains adb and fastboot binaries"),
                ("Samsung USB Driver", "https://developer.samsung.com/android-usb-driver", "For Samsung devices"),
                ("Xiaomi USB Driver", "https://www.xiaomi.com/support", "Check Xiaomi support for official drivers"),
                ("Motorola USB Driver", "https://en-us.support.motorola.com/", "Motorola device manager / drivers")
            };
        }
    }
}
