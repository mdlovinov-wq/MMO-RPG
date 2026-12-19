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
        }

    }
}
