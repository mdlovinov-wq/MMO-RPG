using System;

namespace MMO_RPG
{
    internal abstract class Building
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public BuildingType Type { get; }
        public int ID { get; private set; }
        public Building(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void SetId(int id)
        {
            ID = id;
        }

        public abstract BuildingType GetBuildingType();
    }
}
