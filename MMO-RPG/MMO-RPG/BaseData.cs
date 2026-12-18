using System;
using System.Collections.Generic;

namespace MMO_RPG
{
    internal class BaseData
    {

        public int X { get; set; }
        public int Y { get; set; }
        public Health Health { get; set; }
        public DamageResist DefenseLevel { get; set; }
        public int MaxUnits { get; set; }
        public int Resources { get; set; }
        public bool HasEfficientProduction { get; set; }
        public bool HasImprovedArmor { get; set; }
        public List<Unit> Units { get; set; }

    }
}
