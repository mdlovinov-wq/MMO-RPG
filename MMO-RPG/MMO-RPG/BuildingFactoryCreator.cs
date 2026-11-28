using MMO_RPG;
using System;
using System.Collections.Generic;

internal class BuildingFactoryCreator
{
    private static readonly Dictionary<BuildingType, IBuildingFactory> factories = new Dictionary<BuildingType, IBuildingFactory>()
        {
            { BuildingType.Wall, new WallFactory() },
            { BuildingType.Fortress, new FortressFactory() },
            { BuildingType.Tavern, new TavernFactory() }
        };

    public static IBuildingFactory GetFactory(BuildingType type, int maxUnits = 0)
    {
        if (type == BuildingType.Base)
        {
            return new BaseFactory(maxUnits);
        }

        if (!factories.TryGetValue(type, out IBuildingFactory factory))
        {
            throw new ArgumentException($"Building type {type} does not exist");
        }

        return factory;
    }
}