using System;

namespace CelRickUnlockerTool.Models
{
    public enum OperationStatus
    {
        Pending,
        Running,
        Success,
        Failed,
        Cancelled,
        Interrupted
    }

    public class OperationLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string DeviceBrand { get; set; } = string.Empty;
        public string DeviceModel { get; set; } = string.Empty;
        public string OperationName { get; set; } = string.Empty;
        public OperationStatus Status { get; set; } = OperationStatus.Pending;
        public string? ErrorMessage { get; set; }
        public TimeSpan Duration { get; set; }
        public string? Details { get; set; }

        public string StatusDisplay => Status.ToString();
        public string DurationDisplay => Duration.TotalSeconds < 1
            ? $"{Duration.TotalMilliseconds:0} ms"
            : $"{Duration.TotalSeconds:0.0} s";
    }
}
