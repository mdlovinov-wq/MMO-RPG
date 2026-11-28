using System;

namespace MMO_RPG
{
    internal class FortressFactory : IBuildingFactory
    {
        public Building CreateBuilding(int x, int y)
        {
            return new Fortress(x, y);
        }
    }
}
