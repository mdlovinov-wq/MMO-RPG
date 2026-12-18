using System;
using System.Collections.Generic;

namespace MMO_RPG
{
    internal class BaseData
    {

        public int X { get; set; }
        public int Y { get; set; }
        public int ID { get; set; }
        public int CurrentHealth { get; set; }
        public int MaxHealth { get; set; }
        public double DefenseLevel { get; set; }
        public int MaxUnits { get; set; }
        public int Resources { get; set; }
        public bool HasEfficientProduction { get; set; }
        public bool HasImprovedArmor { get; set; }
        public List<int> UnitsId { get; set; }

    }
}
