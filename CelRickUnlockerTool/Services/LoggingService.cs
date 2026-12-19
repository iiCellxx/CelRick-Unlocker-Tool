using System;
using System.Diagnostics;
using System.IO;

namespace CelRickUnlockerTool.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly string _logDirectory;
        private readonly object _lock = new();

        public LoggingService()
        {
            _logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CelRickUnlockerTool", "Logs");

            Directory.CreateDirectory(_logDirectory);
        }

        public void Info(string message) => Write("INFO", message);
        public void Warning(string message) => Write("WARN", message);
        public void Error(string message, Exception? ex = null)
        {
            var full = ex == null ? message : $"{message} | {ex.GetType().Name}: {ex.Message}";
            Write("ERROR", full);
        }
        public void Debug(string message) => Write("DEBUG", message);

        private void Write(string level, string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            System.Diagnostics.Debug.WriteLine(line);

            try
            {
                lock (_lock)
                {
                    var file = Path.Combine(_logDirectory, $"log_{DateTime.Now:yyyyMMdd}.txt");
                    File.AppendAllText(file, line + Environment.NewLine);
                }
            }
            catch
            {
                // Never crash the app because of logging
            }
        }
    }
}
