using System;
using System.Linq;

namespace MMO_RPG
{
    internal class LoggerHandler : Handler
    {

        private readonly IGameFacade facade;

        public LoggerHandler(IGameFacade facade)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
        }

        public override ICommand Handle(string input)
        {
            string[] parts = input.Split(new[] { ' ', '\t' }, 
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0 || !parts[0].Equals("set", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length < 3)
                throw new ArgumentException("Usage: set <format/log> <type>");

            if (parts[1].Equals("format", StringComparison.OrdinalIgnoreCase))
            {
                if (parts.Length != 3)
                    throw new ArgumentException("Usage: set format <type>");

                if (!Enum.TryParse(parts[2], true, out FormatType formatType) ||
                    !Enum.IsDefined(typeof(FormatType), formatType))
                {
                    throw new ArgumentException("Unknown format type");
                }

                return new FormatCommand(formatType, facade);
            }

            if (parts[1].Equals("log", StringComparison.OrdinalIgnoreCase))
            {
                string loggerType = parts[2].ToLowerInvariant();
                string filePath = null;

                if (loggerType == "file")
                {
                    if (parts.Length != 4)
                    {
                        throw new ArgumentException("Usage: set log file <path>");
                    }

                    filePath = parts[3];
                }
                else if (loggerType == "console" || loggerType == "null")
                {
                    if (parts.Length != 3)
                    {
                        throw new ArgumentException("Usage: set log <console/null>");
                    }
                }
                else
                {
                    throw new ArgumentException("Unknown logger type");
                }

                return new LoggerCommand(facade, loggerType, filePath);
            }

            throw new ArgumentException("Usage: set <format/log> <type>");
        }
    }
}
