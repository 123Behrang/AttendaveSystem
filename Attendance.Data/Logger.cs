// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;
using System.IO;

namespace Attendance.Data
{
    public enum LogType { Info, Warning, Error }

    public static class Logger
    {
        public delegate void LogAddedHandler(LogType type, string message);
        public static event LogAddedHandler OnLogAdded;

        private static readonly string _logFolderPath;

        static Logger()
        {
            string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string appFolderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon");
            _logFolderPath = Path.Combine(appFolderPath, "Logs");
        }

        private static void WriteLog(LogType type, string message)
        {
            try
            {
                string isLoggingEnabled = ConfigManager.Instance.GetSetting("ENABLE_LOGGING") ?? "true";
                if (!bool.TryParse(isLoggingEnabled, out bool shouldLog) || !shouldLog)
                {
                    return;
                }

                if (!Directory.Exists(_logFolderPath))
                {
                    Directory.CreateDirectory(_logFolderPath);
                }

                string logFileName = $"{DateTime.Now:yyyy-MM-dd}.log";
                string logFilePath = Path.Combine(_logFolderPath, logFileName);
                string formattedMessage = $"{DateTime.Now:HH:mm:ss} [{type.ToString().ToUpper()}] - {message}{Environment.NewLine}";

                File.AppendAllText(logFilePath, formattedMessage);
                OnLogAdded?.Invoke(type, formattedMessage);
            }
            catch { }
        }

        public static void Info(string message) => WriteLog(LogType.Info, message);
        public static void Warning(string message) => WriteLog(LogType.Warning, message);
        public static void Error(string message, Exception ex = null)
        {
            string errorMessage = ex == null ? message : $"{message} | Exception: {ex.Message}";
            WriteLog(LogType.Error, errorMessage);
        }
    }
}
