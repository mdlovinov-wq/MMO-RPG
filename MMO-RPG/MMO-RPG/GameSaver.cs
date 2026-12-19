using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using System.Text.Json;

namespace MMO_RPG
{
    internal class GameSaver
    {

        public static void Save(GameMemento memento, string path)
        {
            if (memento == null)
            {
                throw new ArgumentNullException(nameof(memento));
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Invalid save path");
            }

            memento.CheckSum = null;
            memento.Signature = "SAVE_FILE";

            string dataJson = JsonSerializer.Serialize(memento);

            byte[] dataBytes = Encoding.UTF8.GetBytes(dataJson);

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(dataBytes);
                memento.CheckSum = BitConverter.ToString(hash).Replace("-", "");
            }

            string finalJson = JsonSerializer.Serialize(memento);

            string tempPath = path + ".tmp";

            try
            {
                File.WriteAllText(tempPath, finalJson, new UTF8Encoding(false));

                if(File.Exists(path))
                {
                    File.Replace(tempPath, path, null);
                }
                else
                {
                    File.Move(tempPath, path);
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }

    }
}
