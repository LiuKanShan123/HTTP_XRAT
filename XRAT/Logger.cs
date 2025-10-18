using System;
using System.IO;
using System.Threading;

namespace XRAT.Server
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error
    }

    public class Logger
    {
        private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());
        public static Logger Instance => _instance.Value;

        private StreamWriter _logFile;
        private readonly object _lock = new object();
        private LogLevel _minLevel = LogLevel.Info;
        private bool _consoleOutput = true;
        private bool _silentMode = false;

        private Logger()
        {
        }

        public void SetLogFile(string filename)
        {
            lock (_lock)
            {
                _logFile?.Close();
                _logFile = new StreamWriter(filename, true) { AutoFlush = true };
            }
        }

        public void SetMinLevel(LogLevel level)
        {
            _minLevel = level;
        }

        public void SetConsoleOutput(bool enable)
        {
            _consoleOutput = enable;
        }

        public void SetSilentMode(bool enable)
        {
            _silentMode = enable;
        }

        public void Log(LogLevel level, string message)
        {
            if (level < _minLevel) return;

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var levelStr = level.ToString().ToUpper();
            var logMessage = $"[{timestamp}] [{levelStr}] {message}";

            lock (_lock)
            {
                if (_consoleOutput && !_silentMode)
                {
                    Console.WriteLine(logMessage);
                }

                _logFile?.WriteLine(logMessage);
            }
        }

        public void Debug(string message) => Log(LogLevel.Debug, message);
        public void Info(string message) => Log(LogLevel.Info, message);
        public void Warning(string message) => Log(LogLevel.Warning, message);
        public void Warn(string message) => Log(LogLevel.Warning, message);
        public void Error(string message) => Log(LogLevel.Error, message);

        ~Logger()
        {
            _logFile?.Close();
        }
    }
}
