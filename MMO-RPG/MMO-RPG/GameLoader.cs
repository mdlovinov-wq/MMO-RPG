using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace MMO_RPG
{
    internal class GameLoader
    {

        public static GameMemento Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Invalid load file");
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("File not found", path);
            }

            string json = File.ReadAllText(path, Encoding.UTF8);

            GameMemento memento = JsonSerializer.Deserialize<GameMemento>(json);
            FileValidator.Validate(memento);
            return memento;
        }

    }
}
