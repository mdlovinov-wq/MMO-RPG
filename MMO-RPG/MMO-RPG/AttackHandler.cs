using System;

namespace MMO_RPG
{
    internal class AttackHandler : Handler
    {

        private readonly IGameFacade facade;

        public AttackerHandler(IGameFacade facade)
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

            if (parts.Length != 6 ||)
        }

    }
}
