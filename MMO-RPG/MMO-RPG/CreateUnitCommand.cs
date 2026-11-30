using System;

namespace MMO_RPG
{
    internal class CreateUnitCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly UnitType type;
        private readonly int baseId, x, y;

        public CreateUnitCommand(IGameFacade facade, UnitType type, int baseId, int x, int y)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }
            this.facade = facade;
            this.type = type;
            this.baseId = baseId;
            this.x = x;
            this.y = y;
        }

        public string Execute()
        {
            facade.CreateUnit(type, baseId, x, y);
            return $"Unit {type} was made by base {baseId} at ({x}, {y})";
        }
    }
}
