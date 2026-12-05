using System;
using System.Text.Json;

namespace MMO_RPG
{
    internal class JsonFormatter : ILogFormatter
    {
        public string Format(LogEvent logEvent)
        {
            return JsonSerializer.Serialize(new
            {
                timestamp = logEvent.Timestamp,
                level = logEvent.Level,
                source = logEvent.Source,
                message = logEvent.Message
            });
        }
    }
}
