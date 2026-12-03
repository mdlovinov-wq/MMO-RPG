using System;


namespace MMO_RPG
{
    internal class StatsHandler : Handler
    {

        private readonly IGameFacade facade;

        public StatsHandler(IGameFacade facade)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
        }
        public override ICommand Handle(string input)
        {
            string[] parts = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 || !parts[0].Equals("stats", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length == 2 &&
                parts[1].Equals("field", StringComparison.OrdinalIgnoreCase))
            {
                return new StatsCommand(facade, "field", 0);
            }

            if (parts.Length != 3)
            {
                throw new ArgumentException("Usage: stats <unit|base|building> <id>");
            }

            string objectType = parts[1].ToLowerInvariant();

            if (objectType != "unit" && objectType != "base" && objectType != "building")
            {
                throw new ArgumentException("Unknown stats object type: " + objectType);
            }

            if (!int.TryParse(parts[2], out int id) || id < 0)
            {
                throw new ArgumentException("ID must be a non-negative integer");
            }

            return new StatsCommand(facade, objectType, id);
        }
    }
}
