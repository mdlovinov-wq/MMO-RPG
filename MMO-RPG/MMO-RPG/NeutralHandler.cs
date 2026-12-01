using System;
using System.Resources;

namespace MMO_RPG
{
    internal class NeutralHandler : Handler
    {

        private readonly IGameFacade facade;

        public NeutralHandler(IGameFacade facade)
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
                !(parts[0].Equals("create", StringComparison.OrdinalIgnoreCase) &&
                parts[1].Equals("neutral", StringComparison.OrdinalIgnoreCase)))
            {
                return PassToNext(input);
            }

            if ((parts.Length != 5 && parts.Length != 6) || !parts[3].Equals("at", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Usage: create neutral <neutral object type> at <x>,<y> <resources (optionally)>");
            }

            if (!Enum.TryParse(parts[2], true, out NeutralType type) ||
                !Enum.IsDefined(typeof(NeutralType), type))
            {
                throw new ArgumentException($"Unknown neutral object type: {type}");
            }

            string[] coordinates = parts[4].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (coordinates.Length != 2)
            {
                throw new ArgumentException("Usage: create neutral <neutral object type> at <x>,<y>");
            }

            if (!int.TryParse(coordinates[0], out int x) ||
                !int.TryParse(coordinates[1], out int y) ||
                x < 0 || y < 0)
            {
                throw new ArgumentException("Coordinates must be a non-negative integers");
            }

            if (parts.Length == 5)
            {
                return new NeutralCommand(facade, type, x, y);
            }
            else
            {
                if (!int.TryParse(parts[5], out int resources) || resources <= 0)
                {
                    throw new ArgumentException("Resources must be a positive integer");
                }
                return new NeutralCommand(facade, type, x, y, resources);
            }
            
        }
    }
}
