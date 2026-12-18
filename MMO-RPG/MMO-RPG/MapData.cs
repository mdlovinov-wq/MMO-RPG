using System;

namespace MMO_RPG
{
    internal class MapData
    {

        public int Width { get; set; }
        public int Height { get; set; }
        public TerrainMap TerrainMap { get; set; }
        public int MaxUnits { get; set; }
        public int MaxBases { get; set; }
        public int MaxBuildings { get; set; }
        public int NextUnitId { get; set; }
        public int NextBaseId { get; set; }
        public int NextBuildingId { get; set; }

    }
}
