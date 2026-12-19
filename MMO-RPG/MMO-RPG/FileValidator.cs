using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace MMO_RPG
{
    internal class FileValidator
    {
        private static void ValidateIds(
            IEnumerable<int> ids,
            int nextId,
            string objectType)
        {
            HashSet<int> usedIds = new HashSet<int>();

            foreach (int id in ids)
            {
                if (id < 0)
                {
                    throw new ArgumentException($"Invalid {objectType} ID: {id}");
                }

                if (!usedIds.Add(id))
                {
                    throw new ArgumentException($"Duplicate {objectType} ID: {id}");
                }

                if (id >= nextId)
                {
                    throw new ArgumentException($"Invalid next ID for {objectType}");
                }
            }

            if (nextId < 0)
            {
                throw new ArgumentException($"Negative next ID for {objectType}");
            }
        }


        public static void Validate(GameMemento memento)
        {
            if (memento == null)
            {
                throw new ArgumentNullException(nameof(memento));
            }

            if (memento.Signature != "SAVE_FILE")
            {
                throw new ArgumentException("Invalid save file signature");
            }

            if (memento.Version != 1)
            {
                throw new ArgumentException("Unsupported save version");
            } 

            if (string.IsNullOrWhiteSpace(memento.CheckSum))
            {
                throw new ArgumentException("Checksum missing");
            }

            string saveCheckSum = memento.CheckSum;

            try
            {
                memento.CheckSum = null;

                string json = JsonSerializer.Serialize(memento);
                byte[] bytes = Encoding.UTF8.GetBytes(json);

                string actualCheckSum;

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hash = sha256.ComputeHash(bytes);
                    actualCheckSum = BitConverter.ToString(hash).Replace("-", "");
                }

                if (!string.Equals(saveCheckSum, actualCheckSum, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Save file checksum mismatch");
                }
            }
            finally
            {
                memento.CheckSum = saveCheckSum;
            }

            if (memento.BasesData == null || memento.BuildingsData == null ||
                memento.MapData == null || memento.NeutralsData == null || 
                memento.UnitsData == null)
            {
                throw new InvalidOperationException("Save file contains incomplete data");
            }

            if (memento.MapData.Types == null || memento.MapData.Types.Length != memento.MapData.Width)
            {
                throw new ArgumentException("Invalid terrain map data");
            }

            for (int x = 0; x < memento.MapData.Width; x++)
            {
                if (memento.MapData.Types[x] == null || memento.MapData.Types[x].Length != memento.MapData.Height)
                {
                    throw new ArgumentException("Invalid terrain row");
                }
            }


            if (memento.UnitsData.Any(x => x == null) ||
                memento.BasesData.Any(x => x == null) ||
                memento.BuildingsData.Any(x => x == null))
            {
                throw new ArgumentException("Save contains null objects");
            }

            ValidateIds(memento.UnitsData.Select(u => u.ID),
                memento.MapData.NextUnitId,
                "Unit");

            ValidateIds(memento.BasesData.Select(b => b.ID),
                memento.MapData.NextBaseId,
                "Base");

            ValidateIds(memento.BuildingsData.Select(b => b.ID),
                memento.MapData.NextBuildingId,
                "Building");


            HashSet<int> unitIds = new HashSet<int>(memento.UnitsData.Select(u => u.ID));

            HashSet<int> assignedUnits = new HashSet<int>();

            foreach (BaseData baseData in memento.BasesData)
            {
                if (baseData.UnitsId == null)
                {
                    throw new ArgumentException($"Base {baseData.ID} has no unit list");
                }

                if (baseData.UnitsId.Count > baseData.MaxUnits)
                {
                    throw new ArgumentException($"Base {baseData.ID} exceeds unit limit");
                }

                foreach (int unitId in baseData.UnitsId)
                {
                    if (!unitIds.Contains(unitId))
                    {
                        throw new ArgumentException($"Unit {unitId} does not exist");
                    }

                    if (!assignedUnits.Add(unitId))
                    {
                        throw new ArgumentException($"Unit {unitId} is assigned more than once");
                    }
                }
            }


        }

    }
}
