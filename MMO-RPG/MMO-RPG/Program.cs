using System;
using System.IO;

namespace MMO_RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameField field = new GameField(10, 10, 50, 10, 15);
            IGameFacade facade = new GameFacade(field);

            if (args.Length > 0 && args[0] == "savedemo")
            {
                RunSaveLoadDemo();
                Console.ReadKey();
                return;
            }

            ConsoleRender renderer = new ConsoleRender();
            string message = "";

            while (true)
            {
                GameField currentField = facade.GetGameField();

                renderer.RenderGame(
                    currentField,
                    currentField.Width,
                    currentField.Height,
                    message
                );

                string input = Console.ReadLine();

                if (input == null ||
                    input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                try
                {
                    message = facade.ProcessInput(input);
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
        }



        static void RunSaveLoadDemo()
        {
            IGameFacade facade = new GameFacade(
                new GameField(10, 10, 50, 10, 15));

            string savePath = "game1.sav";
            string corruptedPath = "corrupted.sav";
            string midPath = "mid.sav";

            facade.ProcessInput("set log file lab5_demo.log");

            Console.WriteLine("=== TEST 1: SAVE GAME ===");

            facade.ProcessInput("build Base at 1,1 5");
            facade.ProcessInput("create unit Knight base 0 at 2,2");
            facade.ProcessInput("build Wall at 4,4");
            facade.ProcessInput("create neutral Chest at 5,5 4");

            string savedUnit = facade.ProcessInput("stats unit 0");
            string savedBase = facade.ProcessInput("stats base 0");
            string savedField = facade.ProcessInput("stats field");

            Console.WriteLine(facade.ProcessInput("save " + savePath));

            Check(File.Exists(savePath),
                "Save file was created");

            Console.WriteLine("\n=== TEST 2: LOAD GAME ===");

            facade.ProcessInput("move unit 0 right");

            Check(facade.GetGameField().UnitById(0).X == 4,
                "Unit moved before loading");

            Console.WriteLine(facade.ProcessInput("load " + savePath));

            Check(facade.ProcessInput("stats unit 0") == savedUnit,
                "Unit characteristics restored");

            Check(facade.ProcessInput("stats base 0") == savedBase,
                "Base characteristics restored");

            Check(facade.ProcessInput("stats field") == savedField,
                "Field state restored");

            Check(facade.GetGameField().GetBuilding(4, 4) != null,
                "Building restored");

            Check(facade.GetGameField().GetNeutral(5, 5) != null,
                "Neutral object restored");

            Console.WriteLine("\n=== TEST 3: CORRUPTED FILE ===");

            File.Copy(savePath, corruptedPath, true);

            string json = File.ReadAllText(corruptedPath);
            string marker = "\"CheckSum\":\"";

            int index = json.IndexOf( marker, StringComparison.Ordinal);

            Check(index >= 0, "Checksum exists in save file");

            int checksumIndex = index + marker.Length;
            char[] chars = json.ToCharArray();

            chars[checksumIndex] = chars[checksumIndex] == '0' ? '1' : '0';

            File.WriteAllText(
                corruptedPath,
                new string(chars),
                new System.Text.UTF8Encoding(false));

            GameField fieldBefore = facade.GetGameField();
            string statsBefore = facade.ProcessInput("stats field");

            bool loadRejected = false;

            try
            {
                facade.ProcessInput("load " + corruptedPath);
            }
            catch (Exception ex)
            {
                loadRejected = true;
                Console.WriteLine("Expected error: " + ex.Message);
            }

            Check(loadRejected, "Corrupted save rejected");

            Check(Object.ReferenceEquals(
                    fieldBefore, facade.GetGameField()),
                    "Original GameField preserved");

            Check(facade.ProcessInput("stats field") == statsBefore,
                "Game state unchanged after failed load");

            Console.WriteLine("\n=== TEST 4: SAVE DURING GAME ===");

            facade.ProcessInput("save " + midPath);

            int oldX = facade.GetGameField().UnitById(0).X;

            facade.ProcessInput("move unit 0 right");

            int newX = facade.GetGameField().UnitById(0).X;

            Check(newX > oldX,
                "Game continued after saving");

            facade.ProcessInput("load " + midPath);

            Check(facade.GetGameField().UnitById(0).X == oldX,
                "Position restored without restarting");

            Console.WriteLine("\n=== TEST 5: RESTORE IDs ===");

            facade.ProcessInput("create unit Tank base 0 at 3,3");

            Check(facade.GetGameField().UnitById(1).GetUnitType()
                    == UnitType.Tank,
                "New unit received correct ID");


            Console.WriteLine("\n=== TEST 6: GAME PROGRESS ===");

            Base gameBase = facade.GetGameField().BaseById(0);
            gameBase.IncreaseResources(10);

            facade.ProcessInput("research EfficientProduction 0");
            facade.ProcessInput("research ImprovedArmor 0");

            Check(gameBase.HasEfficientProduction,
                "Efficient production researched");

            Check(gameBase.HasImprovedArmor,
                "Improved armor researched");

            int savedResources = gameBase.Resources;
            facade.ProcessInput("save progress.sav");

            Check(File.Exists("progress.sav"),
                "Progress save file created");
            gameBase.IncreaseResources(7);

            Check(gameBase.Resources == savedResources + 7,
                "Resources changed after saving");

            facade.ProcessInput("load progress.sav");

            Base restoredBase = facade.GetGameField().BaseById(0);
            Check(restoredBase.HasEfficientProduction,
                "Efficient production restored");

            Check(restoredBase.HasImprovedArmor,
                "Improved armor restored");

            Check(restoredBase.Resources == savedResources,
                "Base resources restored");


            Console.WriteLine("\n=== ALL TESTS PASSED ===");
        }

        static void Check(bool condition, string description)
        {
            if (!condition)
            {
                throw new Exception("TEST FAILED: " + description);
            }

            Console.WriteLine("[PASS] " + description);
        }


    }
}
