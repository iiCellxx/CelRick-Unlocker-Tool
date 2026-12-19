using System;

namespace CelRickUnlockerTool.Services
{
    public interface ILoggingService
    {
        void Info(string message);
        void Warning(string message);
        void Error(string message, Exception? ex = null);
        void Debug(string message);
    }
}
