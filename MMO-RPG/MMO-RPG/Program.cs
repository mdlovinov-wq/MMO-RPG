using System;

namespace MMO_RPG
{
    internal class Program
    {
        public static void Main()
        {
            ILogger logger = new ConsoleLogger(new TextFormatter());

            logger.Log(new LogEvent("INFO", "UNIT", "Knight moved right"));
        }
       

    }
}
