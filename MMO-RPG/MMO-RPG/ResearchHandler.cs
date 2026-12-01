using System;

namespace MMO_RPG
{
    internal class ResearchHandler : Handler
    {

        private readonly IGameFacade facade;

        public ResearchHandler(IGameFacade facade)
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
                !parts[0].Equals("research", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length != 3)
            {
                throw new ArgumentException("Usage: research <research type> <base id>");
            }

            if (!Enum.TryParse(parts[1], true, out ResearchType type) ||
                !Enum.IsDefined(typeof(ResearchType), type)) 
            {
                throw new ArgumentException("Unknown research type");
            }

            if (!int.TryParse(parts[2], out int baseId) || baseId < 0)
            {
                throw new ArgumentException("ID must be a non-negative integer");
            }

            return new ResearchCommand(facade, type, baseId);
        }
    }
}
