
using System;

namespace MMO_RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameField field = new GameField(10, 10, 50, 10, 15);
            IGameFacade facade = new GameFacade(field);

            if (args.Length > 0 && args[0] == "logdemo")
            {
                RunLoggingDemo(facade);
                Console.ReadKey();
                return;
            }

            ConsoleRender renderer = new ConsoleRender();
            string message = "";

            while (true)
            {
                GameField currentField = facade.GetGameField();

                renderer.RenderGame(
                    currentField,
                    currentField.Width,
                    currentField.Height,
                    message
                );

                string input = Console.ReadLine();

                if (input == null ||
                    input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                try
                {
                    message = facade.ProcessInput(input);
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
        }


        static void RunLoggingDemo(IGameFacade facade)
        {
            Console.WriteLine("=== Демонстрация 1: Console + TXT ===");

            facade.ProcessInput("set log console");
            facade.ProcessInput("set format text");
            facade.ProcessInput("build Base at 1,1 5");

            Console.WriteLine("\n=== Демонстрация 2: File + JSON ===");

            facade.ProcessInput("set format json");
            facade.ProcessInput("set log file game_log.jsonl");
            facade.ProcessInput("create unit Knight base 0 at 2,2");

            Console.WriteLine("Логи записаны в game_log.jsonl");

            Console.WriteLine("\n=== Демонстрация 3: NullLogger ===");

            facade.ProcessInput("set log null");
            facade.ProcessInput("stats unit 0");

            facade.ProcessInput("set log console");
            facade.ProcessInput("stats base 0");

            Console.WriteLine("\n=== Демонстрация 4: CSV -> TXT ===");

            facade.ProcessInput("set format csv");

            facade.ProcessInput("build Tavern at 4,4");

            facade.ProcessInput("set format text");

            facade.ProcessInput("create unit Tank base 0 at 3,3");

            Console.WriteLine("\nДемонстрация завершена.");
        }

    }
}
