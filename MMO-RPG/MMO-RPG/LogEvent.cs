using System;

namespace MMO_RPG
{
    public class LogEvent
    {

        public DateTime Timestamp { get; }
        public string Level { get; }
        public string Source { get; }
        public string Message { get; }

        public LogEvent(string level, string source, string message)
        {
            Timestamp = DateTime.Now;
            Level = level;
            Source = source;
            Message = message;
        }

    }
}
