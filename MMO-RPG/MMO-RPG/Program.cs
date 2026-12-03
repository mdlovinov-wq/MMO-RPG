using System;

namespace MMO_RPG
{
    internal class Program
    {
        public static void Main()
        {
            GameField field = new GameField(10, 10, 50, 10, 15);
            IGameFacade facade = new GameFacade(field);
            ConsoleRender renderer = new ConsoleRender();

            string message = "";

            while (true)
            {
                renderer.RenderGame(
                    field,
                    field.Width,
                    field.Height,
                    message);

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
    }
}