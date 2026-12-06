using System;

namespace MMO_RPG
{
    internal class CsvFormatter : ILogFormatter
    {
        public string Format(LogEvent logEvent)
        {
            return $"{Escape(logEvent.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))};" +
                   $"{Escape(logEvent.Level)};" +
                   $"{Escape(logEvent.Source)};" +
                   $"{Escape(logEvent.Message)}";
                   
        }

        private string Escape(string value)
        {
            value = value ?? "";

            if (value.Contains(";") ||
                value.Contains("\"") ||
                value.Contains("\n") ||
                value.Contains("\r"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}
