using System;

namespace MMO_RPG
{
    internal class WallFactory : IBuildingFactory
    {
        public Building CreateBuilding(int x, int y)
        {
            return new Wall(x, y);
        }
    }
}
