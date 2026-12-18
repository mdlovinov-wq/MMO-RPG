using System;

namespace MMO_RPG
{
    internal class UnitData
    {

        public int X { get; set; }
        public int Y { get; set; }
        public UnitType Type { get; set; }
        public Health Health { get; set; }
        public Armor Armor { get; set; }
        public Attack Attack { get; set; }
        public AttackRange AttackRange { get; set; }
        public AttackSpeed AttackSpeed { get; set; }
        public DamageResist DamageResist { get; set; }
        public MoveSpeed MoveSpeed { get; set; }
        public double TerrainDefenseBonus { get; set; }
        public double TerrainSpeedBonus { get; set; }
        public int CollectResources { get; set; }
        public int ID { get; set; }

    }
}
