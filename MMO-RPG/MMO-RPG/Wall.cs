using System;

namespace MMO_RPG
{
    internal class Wall : Building
    {
        public Wall(int x, int y) : base(x, y)
        {
        }

        public override BuildingType GetBuildingType()
        {
            return BuildingType.Wall;
        }
    }
}
