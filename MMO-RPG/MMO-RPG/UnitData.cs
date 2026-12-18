using System;

namespace MMO_RPG
{
    internal class UnitData
    {

        public int X { get; set; }
        public int Y { get; set; }
        public UnitType Type { get; set; }
        public int CurrentHealth { get; set; }
        public int MaxHealth { get; set; }
        public int CurrentArmor { get; set; }
        public int Damage { get; set; }
        public int CurrentAttackRange { get; set; }
        public int CurrentAttackSpeed { get; set; }
        public double CurrentDamageResist { get; set; }
        public int CurrentMoveSpeed { get; set; }
        public double TerrainDefenseBonus { get; set; }
        public double TerrainSpeedBonus { get; set; }
        public int CollectResources { get; set; }
        public int ID { get; set; }

    }
}
