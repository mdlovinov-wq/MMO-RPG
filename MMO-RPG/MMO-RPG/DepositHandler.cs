using System;

namespace MMO_RPG
{
    internal class DepositHandler : Handler
    {
        private readonly IGameFacade facade;

        public DepositHandler(IGameFacade facade)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
        }

        public override ICommand Handle(string input)
        {
            string[] parts = input.Split(new[] { ' ', '\t' },
                                        StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0 || !parts[0].Equals("deposit", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length != 6 ||
                !parts[1].Equals("unit", StringComparison.OrdinalIgnoreCase) ||
                !parts[3].Equals("to", StringComparison.OrdinalIgnoreCase) ||
                !parts[4].Equals("base", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Usage: deposit unit <unit id> to base <base id>");
            }

            if (!int.TryParse(parts[2], out int unitId) || unitId < 0 ||
                !int.TryParse(parts[5], out int baseId) || baseId < 0)
            {
                throw new ArgumentException("IDs must be non-negative integers");
            }

            return new DepositCommand(facade, unitId, baseId);
        }
    }
}