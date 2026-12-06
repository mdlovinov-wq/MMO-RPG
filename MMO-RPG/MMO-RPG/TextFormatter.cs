using System;
using System.Reflection.Emit;

namespace MMO_RPG
{
    internal class TextFormatter : ILogFormatter
    {
        public string Format(LogEvent logEvent)
        {
            return $"[{logEvent.Timestamp:yyyy:MM:dd HH:mm::ss}] " +
                   $"[{logEvent.Level}] " +
                   $"[{logEvent.Source}] " +
                   logEvent.Message;
        }
    }
}
