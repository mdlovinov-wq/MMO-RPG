using System;
using System.Collections.Generic;

namespace MMO_RPG
{
    internal class UnitFactoryCreator
    {

        private static readonly Dictionary<UnitType, IUnitFactory> factories = new Dictionary<UnitType, IUnitFactory>()
        {
            { UnitType.Knight, new KnightFactory() },
            { UnitType.Tank, new TankFactory() },
            { UnitType.PhantomAssasin, new PhantomAssasinFactory() },
            { UnitType.BountyHunter, new BountyHunterFactory() },
            { UnitType.Healer, new HealerFactory() },
            { UnitType.Sorcerer, new SorcererFactory() }
        };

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
