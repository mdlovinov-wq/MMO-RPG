using System;

namespace MMO_RPG
{
    internal interface IBuildingFactory
    {

        Building CreateBuilding(int x, int y);

    }
}
