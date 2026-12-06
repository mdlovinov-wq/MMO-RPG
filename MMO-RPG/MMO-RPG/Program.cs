using System;
using System.IO;

namespace MMO_RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LoggerProxy logger = new LoggerProxy();

            // Консоль, обычный текст
            logger.Log(new LogEvent(
                "INFO", "UNIT", "Knight moved right"));

            // Переключаем на JSON
            logger.SetFormatter(new JsonFormatter());

            logger.Log(new LogEvent(
                "INFO", "COMBAT", "Knight attacked Tank"));

            // Теперь пишем JSON в файл
            logger.SetLogger("file", "game_log.json");

            logger.Log(new LogEvent(
                "INFO", "BASE", "Knight created"));

            // Отключаем логирование
            logger.SetLogger("null");

            logger.Log(new LogEvent(
                "INFO", "UNIT", "This event will not be recorded"));

            // Включаем снова
            logger.SetFormatter(new TextFormatter());
            logger.SetLogger("console");

            logger.Log(new LogEvent(
                "INFO", "USER", "Logging enabled again"));

            Console.ReadKey();
        }


    }
}
