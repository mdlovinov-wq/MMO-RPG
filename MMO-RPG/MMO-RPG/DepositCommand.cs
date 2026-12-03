using System;

namespace MMO_RPG
{
    internal class DepositCommand : ICommand
    {
        private readonly IGameFacade facade;
        private readonly int unitId;
        private readonly int baseId;

        public DepositCommand(IGameFacade facade, int unitId, int baseId)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
            this.unitId = unitId;
            this.baseId = baseId;
        }

        public string Execute()
        {
            facade.DepositResources(unitId, baseId);

            return $"Unit {unitId} delivered resources to base {baseId}";
        }
    }
}