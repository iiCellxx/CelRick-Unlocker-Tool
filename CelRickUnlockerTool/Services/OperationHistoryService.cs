using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CelRickUnlockerTool.Models;
using Newtonsoft.Json;

namespace CelRickUnlockerTool.Services
{
    public class OperationHistoryService : IOperationHistoryService
    {
        private readonly string _historyPath;
        private readonly List<OperationLog> _logs = new();
        private readonly object _lock = new();

        public OperationHistoryService()
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CelRickUnlockerTool");
            Directory.CreateDirectory(dir);
            _historyPath = Path.Combine(dir, "operation_history.json");
            Load();
        }

        public IReadOnlyList<OperationLog> GetAll()
        {
            lock (_lock)
            {
                return _logs.OrderByDescending(l => l.Timestamp).ToList();
            }
        }

        public IReadOnlyList<OperationLog> Search(string? query, string? operationFilter = null)
        {
            lock (_lock)
            {
                var q = query?.Trim() ?? "";
                return _logs
                    .Where(l =>
                        (string.IsNullOrEmpty(operationFilter) ||
                         l.OperationName.Equals(operationFilter, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrEmpty(q) ||
                         l.DeviceBrand.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                         l.DeviceModel.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                         l.OperationName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                         (l.ErrorMessage?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)))
                    .OrderByDescending(l => l.Timestamp)
                    .ToList();
            }
        }

        public void Add(OperationLog log)
        {
            lock (_lock)
            {
                _logs.Add(log);
                // Keep last 500 entries
                if (_logs.Count > 500)
                    _logs.RemoveRange(0, _logs.Count - 500);
                Save();
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _logs.Clear();
                Save();
            }
        }

        public string ExportReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("CelRick Unlocker Tool — Service Report");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine(new string('-', 60));

            foreach (var log in GetAll())
            {
                sb.AppendLine($"[{log.Timestamp:yyyy-MM-dd HH:mm:ss}] {log.OperationName}");
                sb.AppendLine($"  Device : {log.DeviceBrand} {log.DeviceModel}");
                sb.AppendLine($"  Status : {log.Status}");
                sb.AppendLine($"  Duration: {log.DurationDisplay}");
                if (!string.IsNullOrEmpty(log.ErrorMessage))
                    sb.AppendLine($"  Error  : {log.ErrorMessage}");
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_historyPath))
                {
                    var json = File.ReadAllText(_historyPath);
                    var loaded = JsonConvert.DeserializeObject<List<OperationLog>>(json);
                    if (loaded != null)
                    {
                        lock (_lock)
                        {
                            _logs.Clear();
                            _logs.AddRange(loaded);
                        }
                    }
                }
            }
            catch
            {
                // Start empty on failure
            }
        }

        private void Save()
        {
            try
            {
                lock (_lock)
                {
                    var json = JsonConvert.SerializeObject(_logs, Formatting.Indented);
                    File.WriteAllText(_historyPath, json);
                }
            }
            catch
            {
                // Ignore
            }
        }
    }
}
