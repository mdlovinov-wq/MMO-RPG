using System;

namespace MMO_RPG
{
    internal class HealCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly int unitId, amount;

        public HealCommand(IGameFacade facade, int unitId, int amount)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }

            this.facade = facade;
            this.unitId = unitId;
            this.amount = amount;
        }

        public string Execute()
        {
            facade.HealUnit(unitId, amount);
            return $"Unit has been healed for {amount} HP";
        }
    }
}
