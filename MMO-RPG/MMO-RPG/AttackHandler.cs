using System;

namespace MMO_RPG
{
    internal class AttackHandler : Handler
    {

        private readonly IGameFacade facade;

        public AttackHandler(IGameFacade facade)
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
                !parts[0].Equals("attack", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }

            if (parts.Length != 6 || !parts[1].Equals("unit", StringComparison.OrdinalIgnoreCase) ||
                !parts[3].Equals("target", StringComparison.OrdinalIgnoreCase) ||
                !(parts[4].Equals("unit", StringComparison.OrdinalIgnoreCase) &&
                parts[4].Equals("base", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentNullException("Usage: attack unit <attacker id> target <unit/base> <target id>");
            }

            if (!int.TryParse(parts[2], out int attackerId) || attackerId < 0)
            {
                throw new ArgumentException("ID must be a non-negative integer");
            }

            if (!int.TryParse(parts[5], out int targetId) || targetId < 0)
            {
                throw new ArgumentException("ID must be a non-negative integer");
            }

            if (parts[4].Equals("unit", StringComparison.OrdinalIgnoreCase))
            {
                return new AttackCommand(facade, attackerId, targetId, TargetType.Unit);
            }
            else
            {
                return new AttackCommand(facade, attackerId, targetId, TargetType.Base);
            }
        }

    }
}
