using System;
using System.Collections.Generic;

namespace MMO_RPG
{
    internal class FactoryCreator
    {

        private readonly Dictionary<UnitType, IUnitFactory> factories = new
        {
            UnitType.Knight: new KnightFactory(),
            UnitType.Tank: new TankFactory(),
            UnitType.PhantomAssasin: new PhantomAssasinFactory(),
            UnitType.BountyHunter: new BountyHunter(),
            UnitType.Healer: new HealerFactory(),
            UnitType.Sorcerer: new SorcererFactory()
        }

        public static IUnitFactory GetFactory(UnitType type)
        {
            if (!factories.ContainsKey(type))
            {
                throw new ArgumentException($"Unit type {type} does not exist");
            }
            return factories[type];
        }


    }
}
