using MMO_RPG;
using System;

internal class BaseFactory : IBuildingFactory
{
    private readonly int maxUnits;

    public BaseFactory(int maxUnits)
    {
        if (maxUnits <= 0)
        { 
            throw new ArgumentOutOfRangeException(nameof(maxUnits)); 
        }

        this.maxUnits = maxUnits;
    }

    public Building CreateBuilding(int x, int y)
    {
        return new Base(x, y, maxUnits, new Health(100), new DamageResist(0), 10);
    }
}