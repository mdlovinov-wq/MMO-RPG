using System;

namespace MMO_RPG
{
    internal class CreateUnitHandler : Handler
    {

        private readonly IGameFacade facade;
        public CreateUnitHandler(IGameFacade facade)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
        }

        public override ICommand Handle(string input)
        {
            string[] parts = input.Split(new[] { ' ', '\t' }, 
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0 || 
                !parts[0].Equals("create", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length != 6 ||
                !parts[2].Equals("base", StringComparison.OrdinalIgnoreCase ||
                !parts[4].Equals("at", StringComparison.OrdinalIgnoreCase)
            {
                throw new ArgumentException("Usage: create <unit type> base <base ID> at <x>,<y>");
            }

            if (!Enum.TryParse(parts[1], true, out UnitType type) ||
                !Enum.IsDefined(typeof(UnitType), type))
            {
                throw new ArgumentException($"Unknown unit type {type}");
            }

            if (!int.TryParse(parts[3], out int baseId) || id < 0)
            {
                throw new ArgumentException("ID must be a non-negative integer");
            }

            string[] coordinates = parts[5].Split(',', StringSplitOptions.RemoveEmptyEntries);

            if (coordinates.Length != 2)
            {
                throw new ArgumentException("Usage: create <unit type> base <base ID> at <x>,<y>");
            }

            if (!int.TryParse(coordinates[0], out int x) ||
                !int.TryParse(coordinates[1], out int y) ||
                x < 0 || y < 0)
            {
                throw new ArgumentException("Coordinates must be a non-negative integers");
            }

            return new CreateUnitCommand(facade, type, baseId, x, y);
        }
    }
}
