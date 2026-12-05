using System;

namespace MMO_RPG
{
    internal class ConsoleLogger : ILogger
    {
        private readonly ILogFormatter formatter;

        public ConsoleLogger(ILogFormatter formatter)
        {
            this.formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        }
        public void Log(LogEvent logEvent)
        {
            Console.WriteLine(formatter.Format(logEvent));
        }
    }
}
