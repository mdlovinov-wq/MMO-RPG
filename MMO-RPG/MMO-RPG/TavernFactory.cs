using System;

namespace MMO_RPG
{
    internal class TavernFactory : IBuildingFactory
    {
        public Building CreateBuilding(int x, int y)
        {
            return new Tavern(x, y);
        }
    }
}
