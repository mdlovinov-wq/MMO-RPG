using System;
using System.Runtime.CompilerServices;

namespace MMO_RPG
{
    internal class BuildCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly BuildingType type;
        private readonly int x, y, maxUnits;

        public BuildCommand(IGameFacade facade, BuildingType type, int x, int y, int maxUnits=0)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
            this.type = type;
            this.x = x;
            this.y = y;
            this.maxUnits = maxUnits;
        }

        public string Execute()
        {
            facade.BuildBuilding(type, x, y, maxUnits);
            return $"Building {type} was built at {x}, {y}";
        }

    }
}
