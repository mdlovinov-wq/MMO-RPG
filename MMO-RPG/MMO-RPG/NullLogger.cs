using System;

namespace MMO_RPG
{
    public class NullLogger : ILogger
    {
        public void Log(LogEvent logEvent)
        {
        }
    }
}
