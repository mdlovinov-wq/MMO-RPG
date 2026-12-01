using System;

namespace MMO_RPG
{
    internal class Program
    {
        public static void Main()
        {
            GameField field = new GameField(10, 10, 50, 10, 10);
            IGameFacade facade = new GameFacade(field);
            ConsoleRender renderer = new ConsoleRender();

            Handler handler = new CreateUnitHandler(facade);

            handler
                .SetNext(new MoveHandler(facade))
                .SetNext(new AttackHandler(facade))
                .SetNext(new BuildHandler(facade))
                .SetNext(new NeutralHandler(facade))
                .SetNext(new HealHandler(facade))
                .SetNext(new ResearchHandler(facade))
                .SetNext(new StatsHandler(facade));

            string message = "";

            while (true)
            {
                renderer.RenderGame(field, field.Width, field.Height, message);

                string input = Console.ReadLine();

                if (input == null || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                try
                {
                    ICommand command = handler.Handle(input);
                    message = command.Execute();
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
        }
    }
}