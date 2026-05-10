using System;
using System.IO;

namespace torinOS.Infra
{
    public static class Logger
    {
        private static readonly object _lock = new object();
        private static readonly string _logDir;

        static Logger()
        {
            _logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(_logDir))
                Directory.CreateDirectory(_logDir);
        }

        public static void Info(string message) => Write("INFO", message, null);

        public static void Error(string message, Exception ex = null) => Write("ERROR", message, ex);

        private static void Write(string level, string message, Exception ex)
        {
            try
            {
                var logFile = Path.Combine(_logDir, $"torinos_{DateTime.Today:yyyy-MM-dd}.log");
                var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                if (ex != null)
                    entry += $"\r\n  Exceção: {ex.GetType().Name}: {ex.Message}\r\n  StackTrace: {ex.StackTrace}";
                entry += "\r\n";

                lock (_lock)
                    File.AppendAllText(logFile, entry, System.Text.Encoding.UTF8);
            }
            catch { }
        }
    }
}
