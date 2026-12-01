using System;

namespace MMO_RPG
{
    internal class BuildHandler : Handler
    {

        private readonly IGameFacade facade;

        public BuildHandler(IGameFacade facade)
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

            if (parts.Length == 0 ||
                !parts[0].Equals("build", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if ((parts.Length != 4 && parts.Length != 5) ||
                !parts[2].Equals("at", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Usage: build <building type> at <x>,<y> <max units (optionnaly)>");
            }

            if (!Enum.TryParse(parts[1], true, out BuildingType type) ||
                !Enum.IsDefined(typeof(BuildingType), type))
            {
                throw new ArgumentException("Unknown building type");
            }

            string[] coordinates = parts[3].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (coordinates.Length != 2)
            {
                throw new ArgumentException("Usage: build <building type> at <x>,<y> <max units (optionnaly)>");
            }

            if (!int.TryParse(coordinates[0], out int x) ||
                !int.TryParse(coordinates[1], out int y) ||
                x < 0 || y < 0)
            {
                throw new ArgumentException("Coordinates must be a non-negative integers");
            }

            if (parts.Length == 4)
            {
                return new BuildCommand(facade, type, x, y);
            }
            else
            {
                if (!int.TryParse(parts[4], out int maxUnits) || maxUnits <= 0)
                {
                    throw new ArgumentException("Count of units must be a positive integer");
                }
                return new BuildCommand(facade, type, x, y, maxUnits);
            }
        }

    }
}
