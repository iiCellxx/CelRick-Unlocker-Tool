using System;
using System.Collections.Generic;
using System.Linq;

namespace CelRickUnlockerTool.Models
{
    public class DeviceProfile
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Codename { get; set; } = string.Empty;
        public string AndroidVersion { get; set; } = string.Empty;
        public string? Chipset { get; set; }
        public List<string> SupportedConnectionModes { get; set; } = new();
        public List<string> SupportedOperations { get; set; } = new();
        public List<string> RequiredDrivers { get; set; } = new();
        public List<string> VerifiedProcedures { get; set; } = new();
        public List<string> KnownLimitations { get; set; } = new();
        public bool SupportsAdbReset { get; set; }
        public bool SupportsFastbootReset { get; set; }
        public string? FrpGuidanceNotes { get; set; }

        public bool IsUnlockable => SupportsAdbReset || SupportsFastbootReset ||
            SupportedOperations.Contains("FactoryResetGuidance", StringComparer.OrdinalIgnoreCase);
    }
}
