
using System;

namespace MMO_RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "demo")
            {
                RunDemo();
                return;
            }

            GameField field = NewField();
            IGameFacade facade = new GameFacade(field);
            ConsoleRender renderer = new ConsoleRender();

            string message = "";

            while (true)
            {
                renderer.RenderGame(field, field.Width, field.Height, message);

                string input = Console.ReadLine();

                if (input == null || input.Equals(
                    "exit", StringComparison.OrdinalIgnoreCase))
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

        static GameField NewField()
        {
            return new GameField(10, 10, 50, 10, 15);
        }

        static void RunCommand(IGameFacade facade, string input)
        {
            Console.WriteLine("> " + input);
            Console.WriteLine(facade.ProcessInput(input));
            Console.WriteLine();
        }

        static void Check(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception("Test failed: " + message);
            }

            Console.WriteLine("[OK] " + message);
        }

        static void RunTest(string name, Action test)
        {
            Console.WriteLine("\n========== " + name + " ==========");

            try
            {
                test();
                Console.WriteLine("[PASS] " + name);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[FAIL] " + name);
                Console.WriteLine(ex.Message);
            }
        }

        static void RunDemo()
        {
            RunTest("1. Создание базы и юнитов", Demo1);
            RunTest("2. Перемещение и атака", Demo2);
            RunTest("3. Строительство и исследование", Demo3);
            RunTest("4. Сбор ресурсов", Demo4);
            RunTest("5. Обработка ошибок", Demo5);

            Console.WriteLine("\nДемонстрация завершена.");
            Console.ReadKey();
        }

        static void Demo1()
        {
            GameField field = NewField();
            IGameFacade facade = new GameFacade(field);

            RunCommand(facade, "build Base at 1,1 5");
            RunCommand(facade, "create unit Knight base 0 at 2,2");
            RunCommand(facade, "create unit Tank base 0 at 3,3");
            RunCommand(facade, "stats base 0");
            RunCommand(facade, "stats unit 0");

            Check(field.BasesCount() == 1, "Создана одна база");
            Check(field.UnitsCount() == 2, "Созданы два юнита");
            Check(field.BaseById(0).Resources == 4,
                "За двух юнитов списано 6 ресурсов");
            RunCommand(facade, "stats field");
        }

        static void Demo2()
        {
            GameField field = NewField();
            IGameFacade facade = new GameFacade(field);

            RunCommand(facade, "build Base at 0,0 5");
            RunCommand(facade, "create unit Knight base 0 at 2,2");
            RunCommand(facade, "create unit Sorcerer base 0 at 5,2");

            Unit attacker = field.UnitById(0);
            Unit target = field.UnitById(1);

            int healthBefore = target.Health.Current;

            RunCommand(facade, "move unit 0 right");

            Check(attacker.X == 4 && attacker.Y == 2,
                "Рыцарь переместился с учётом скорости");

            RunCommand(facade, "attack unit 0 target unit 1");

            Check(target.Health.Current < healthBefore,
                "Здоровье противника уменьшилось");

            RunCommand(facade, "stats unit 1");
        }

        static void Demo3()
        {
            GameField field = NewField();
            IGameFacade facade = new GameFacade(field);

            RunCommand(facade, "build Base at 1,1 5");
            RunCommand(facade, "build Tavern at 4,4");

            Check(field.GetBuilding(4, 4) != null,
                "Таверна появилась на поле");

            RunCommand(facade, "research ImprovedArmor 0");

            Check(field.BaseById(0).HasImprovedArmor,
                "Исследование улучшения брони выполнено");

            RunCommand(facade, "create unit Knight base 0 at 2,2");

            Check(field.UnitById(0).Armor.Current == 32,
                "Новый рыцарь получил +2 к броне");

            RunCommand(facade, "stats unit 0");
            RunCommand(facade, "stats base 0");
        }


        static void Demo4()
        {
            GameField field = NewField();
            IGameFacade facade = new GameFacade(field);

            RunCommand(facade, "build Base at 0,1 5");
            RunCommand(facade, "create unit Knight base 0 at 4,2");
            RunCommand(facade, "create neutral Chest at 2,2 10");

            Unit unit = field.UnitById(0);
            Base gameBase = field.BaseById(0);

            int resourcesBefore = gameBase.Resources;

            RunCommand(facade, "move unit 0 left");

            Check(unit.X == 2 && unit.Y == 2,
                "Юнит дошёл до сундука");

            Check(unit.CollectResources == 10,
                "Юнит собрал 10 ресурсов");

            Check(field.GetNeutral(2, 2) == null,
                "Сундук исчез после сбора");
            RunCommand(facade, "move unit 0 left");

            Check(unit.X == 0 && unit.Y == 2,
                "Юнит вернулся к базе");

            RunCommand(facade, "deposit unit 0 to base 0");

            Check(gameBase.Resources == resourcesBefore + 10,
                "База получила 10 ресурсов");

            Check(unit.CollectResources == 0,
                "Юнит передал все ресурсы");

            RunCommand(facade, "stats base 0");
        }


        static void Demo5()
        {
            GameField field = NewField();
            IGameFacade facade = new GameFacade(field);

            CheckError(facade, "create");
            CheckError(facade, "move unit abc right");
            CheckError(facade, "build Base at 2,2");
            CheckError(facade, "unknown command");
            CheckError(facade, "stats unit 999");
        }

        static void CheckError(IGameFacade facade, string input)
        {
            Console.WriteLine("> " + input);

            try
            {
                facade.ProcessInput(input);
                throw new Exception("Команда ошибочна, но была принята: " + input);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("[OK] Ошибка обработана: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("[OK] Ошибка обработана: " + ex.Message);
            }
        }

    }
}
