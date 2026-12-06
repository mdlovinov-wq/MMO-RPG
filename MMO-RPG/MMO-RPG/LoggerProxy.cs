using System;

namespace MMO_RPG
{
    internal class LoggerProxy : ILogger
    {
        private ILogger currentLogger;
        private ILogFormatter formatter;
        private string loggerType;
        private string filePath;

        public LoggerProxy()
        {
            formatter = new TextFormatter();
            loggerType = "console";
            currentLogger = new ConsoleLogger(formatter);
        }
        public void Log(LogEvent logEvent)
        {
            currentLogger.Log(logEvent);
        }

        public void SetLogger(string type, string path = null)
        {
            switch (type.ToLowerInvariant())
            {
                case "console":
                    currentLogger = new ConsoleLogger(formatter);
                    loggerType = "console";
                    break;

                case "file":
                    currentLogger = new FileLogger(path, formatter);
                    loggerType = "file";
                    filePath = path;
                    break;

                case "null":
                    currentLogger = new NullLogger();
                    loggerType = "null";
                    break;

                default:
                    throw new ArgumentException("Unknown logger type");
            }
        }

        public void SetFormatter(ILogFormatter newFormatter)
        {
            formatter = newFormatter ?? throw new ArgumentNullException(nameof(newFormatter));

            switch (loggerType)
            {
                case "console":
                    currentLogger = new ConsoleLogger(formatter);
                    break;

                case "file":
                    currentLogger = new FileLogger(filePath, formatter);
                    break;
            }
        }
    }
}
