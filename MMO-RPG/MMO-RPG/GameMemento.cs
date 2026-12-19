using System;
using System.Collections.Generic;

namespace MMO_RPG
{
    internal class GameMemento
    {

        public List<UnitData> UnitsData { get; set; }
        public List<BaseData> BasesData { get; set; }
        public MapData MapData { get; set; }
        public List<NeutralData> NeutralsData { get; set; }
        public List<BuildingData> BuildingsData { get; set; }

        public int Version { get; set; }
        public string CheckSum { get; set; }
        public string Signature { get; set; }

    }
}
