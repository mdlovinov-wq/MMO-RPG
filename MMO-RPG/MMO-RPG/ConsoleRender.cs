using System;

namespace MMO_RPG
{
    internal class ConsoleRender
    {

        public void Render(GameField gameField, int width, int height)
        {
            for (int row = 0; row < height + 2; row++)
            {
                ClearLine(row);
            }
            Console.SetCursorPosition(0, 0);

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            

            for (int x = 0; x < width + 2; x++)
            {
                Console.Write("X ");
            }
            Console.WriteLine();

            for (int y = 0; y < height; y++)
            {
                Console.Write("X");

                for (int x = 0; x < width; x++)
                {
                    if (gameField.GetUnit(x, y) != null)
                    {
                        UnitType type = gameField.GetUnit(x, y).GetUnitType();
                        switch (type)
                        {
                            case UnitType.Tank:
                                Console.Write(" T");
                                break;
                            case UnitType.Knight:
                                Console.Write(" K");
                                break;
                            case UnitType.PhantomAssasin:
                                Console.Write(" P");
                                break;
                            case UnitType.BountyHunter:
                                Console.Write(" B");
                                break;
                            case UnitType.Healer:
                                Console.Write(" H");
                                break;
                            case UnitType.Sorcerer:
                                Console.Write(" S");
                                break;
                        }
                    }

                    else if (gameField.GetBase(x, y) != null)
                    {
                        Console.Write("🏢");
                    }
                    else if (gameField.GetBuilding(x, y) != null)
                    {
                        BuildingType type = gameField.GetBuilding(x, y).GetBuildingType();
                        switch(type)
                        {

                            case BuildingType.Tavern:
                                Console.Write("🛖");
                                break;
                            case BuildingType.Fortress:
                                Console.Write(" F");
                                break;
                            case BuildingType.Wall:
                                Console.Write(" W");
                                break;

                        }
                    }
                    else if (gameField.GetNeutral(x, y) != null)
                    {
                        NeutralType type = gameField.GetNeutral(x, y).GetNeutralType();
                        switch (type)
                        {
                            case NeutralType.Altar:
                                Console.Write(" *");
                                break;
                            case NeutralType.Chest:
                                Console.Write(" +");
                                break;
                            case NeutralType.Trap:
                                Console.Write(" -");
                                break;
                            case NeutralType.Source:
                                Console.Write(" ^");
                                break;
                        }
                    }
                    else
                    {
                        TerrainType type = gameField.TerrainMap.GetTerrain(x, y).GetTerrainType();
                        switch (type)
                        {
                            case TerrainType.Plain:
                                Console.Write(" .");
                                break;
                            case TerrainType.Forest:
                                Console.Write("🌲");
                                break;
                            case TerrainType.Mountain:
                                Console.Write(" ▲");
                                break;
                            case TerrainType.Swamp:
                                Console.Write(" ≈");
                                break;

                        }
                    }
                }
                Console.WriteLine(" X");
            }
            for (int x = 0; x < width + 2; x++)
            {
                Console.Write("X ");
            }

            Console.WriteLine();
        }


        public void RenderGame(GameField gameField, int width, int height, string message)
        {
            int messageRow = height + 3;
            int inputRow = Console.WindowHeight - 2;
            int messageHeight = inputRow - messageRow - 1;

            if (messageHeight < 1)
            {
                throw new InvalidOperationException("Console window is too small.");
            }

            Render(gameField, width, height);

            string[] lines = (message ?? "").Split('\n');

            int index = 0;

            do
            {
                for (int i = 0; i < messageHeight; i++)
                {
                    ClearLine(messageRow + i);
                }
                for (int i = 0; i < messageHeight && index < lines.Length; i++)
                {
                    Console.SetCursorPosition(0, messageRow + i);

                    string line = lines[index++].TrimEnd('\r');

                    if (line.Length >= Console.WindowWidth)
                    {
                        line = line.Substring(0, Console.WindowWidth - 1);
                    }

                    Console.Write(line);
                }

                ClearLine(inputRow);

                if (index < lines.Length)
                {
                    Console.Write("Press any key for more...");
                    Console.SetCursorPosition(0, inputRow);
                    Console.ReadKey(true);
                }

            } while (index < lines.Length);

            ClearLine(inputRow);
            Console.Write("Command: ");
        }


        private void ClearLine(int row)
        {
            Console.SetCursorPosition(0, row);
            Console.Write(new string(' ', Console.WindowWidth - 1));

            Console.SetCursorPosition(0, row);
        }

    }


}
