using System;

namespace MMO_RPG
{
    internal class Fortress : Building
    {
        public Fortress(int x, int y) : base(x, y)
        {
        }

        public override BuildingType GetBuildingType()
        {
            return BuildingType.Fortress;
        }
    }
}
