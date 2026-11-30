using System;

namespace MMO_RPG
{
    internal class HealHandler : Handler
    {

        private readonly IGameFacade facade;

        public HealHandler(IGameFacade facade)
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

            if (parts.Length == 0 || !parts[0].Equals("heal", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length != 5 ||
                !parts[1].Equals("unit", StringComparison.OrdinalIgnoreCase) ||
                !parts[3].Equals("for", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Usage: heal unit <unit id> for <amount>");
            }

            if (!int.TryParse(parts[2], out int unitId) || unitId < 0)
            {
                throw new ArgumentException("ID must be a non-negative integer");
            }

            if (!int.TryParse(parts[4], out int amount) || amount <= 0)
            {
                throw new ArgumentException("HP amount must be a positive integer");
            }

            return new HealCommand(facade, unitId, amount);
        }
    }
}
