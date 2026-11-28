using System;

namespace MMO_RPG
{
    internal class Tavern : Building
    {
        public Tavern(int x, int y) : base(x, y)
        {
        }

        public override BuildingType GetBuildingType()
        {
            return BuildingType.Tavern;
        }
    }
}
