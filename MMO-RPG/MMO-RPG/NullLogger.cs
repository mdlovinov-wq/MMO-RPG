using System;

namespace MMO_RPG
{
    internal class NullLogger : ILogger
    {
        public void Log(LogEvent logEvent)
        {
        }
    }
}