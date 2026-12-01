using System;

namespace MMO_RPG
{
    internal class MoveHandler : Handler
    {

        private readonly IGameFacade facade;

        public MoveHandler(IGameFacade facade)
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

            if (parts.Length == 0 || !parts[0].Equals("move", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length != 4 || !parts[1].Equals("unit", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Usage: move unit <id> <left|right|up|down>");
            }

            if (!int.TryParse(parts[2], out int id) || id < 0)
            {
                throw new ArgumentException("Invalid unit ID");
            }

            if (!Enum.TryParse(parts[3], true, out Direction direction) || !Enum.IsDefined(typeof(Direction), direction))
            {
                throw new ArgumentException("Unknown movement direction");
            }

            return new MoveCommand(facade, id, direction);
        }
    }
}
