using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace MMO_RPG
{
    internal class GameMediator
    {
        private readonly GameField gameField;
        private readonly LoggerProxy logger = new LoggerProxy();
        public GameMediator(GameField gameField)
        {
            if (gameField == null)
            {
                throw new ArgumentNullException(nameof(gameField));
            }
            this.gameField = gameField;
        }

        public Unit CreateUnit(UnitType type, int baseId, int x, int y)
        {
            Base gameBase = gameField.BaseById(baseId);
            IUnitFactory factory = UnitFactoryCreator.GetFactory(type);
            if (gameBase == null)
            {
                throw new ArgumentNullException(nameof(gameBase));
            }
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }
            if (!ReferenceEquals(gameField.GetBase(gameBase.X, gameBase.Y), gameBase))
            {
                throw new InvalidOperationException("Base doesn't exist on field");
            }
            if (!gameField.IsCellValid(x, y))
            {
                throw new InvalidOperationException("You can't create unit here");
            }
            if (gameField.IsFull)
            {
                throw new InvalidOperationException("Maximum number of units on field reached");
            }

            Unit unit = gameBase.CreateUnit(factory, x, y);
            gameField.AddUnit(unit, x, y);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "BASE",
                                    $"Created: {unit}"
            ));
            return unit;
        }

        public Building BuildBuilding(int x, int y, BuildingType type, int maxUnits)
        {
            if (!gameField.IsCellValid(x, y))
            {
                throw new InvalidOperationException("You can't create base here");
            }
            IBuildingFactory factory = BuildingFactoryCreator.GetFactory(type, maxUnits);
            Building building = factory.CreateBuilding(x, y);

            if (building is Base gameBase)
            {
                gameField.AddBase(gameBase, x, y);
            }
            else
            {
                gameField.AddBuilding(building, x, y);
            }
            logger.Log(new LogEvent(
                                    "INFO",
                                    "BASE",
                                    $"Built {type} at ({x}, {y})"
            ));
            return building;
        }

        public void MoveUnit(int unitId, Direction direction)
        {
            Unit unit = gameField.UnitById(unitId);
            List<int> newCoordinates = gameField.NewCoordinates(unit, direction);
            int x = newCoordinates[0];
            int y = newCoordinates[1];
            if (!gameField.IsCellValid(x, y))
            {
                throw new InvalidOperationException("You can't move unit here");
            }

            ITerrain terrain = gameField.TerrainMap.GetTerrain(x, y);
            if (terrain.IsStuck(unit))
            {
                throw new InvalidOperationException("Unit stucked");
            }

            if (!terrain.IsPassable(unit))
            {
                throw new InvalidOperationException("Terrain is not passable");

            }
            gameField.MoveUnit(unit, x, y);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "UNIT",
                                    $"Moved: {unit}"
            ));
            unit.SetTerrainDefenseBonus(terrain.GetDefenseBonus(unit));
            unit.SetTerrainSpeedBonus(terrain.GetSpeedModifier(unit));
            NeutralObjects neutral = gameField.GetNeutral(x, y);

            if (neutral != null)
            {
                int oldHealth = unit.Health.Current;
                int oldResources = unit.CollectResources;
                int oldDamage = unit.Attack.Damage;
                int oldRange = unit.AttackRange.Current;
                int oldSpeed = unit.MoveSpeed.Current;

                switch (neutral.GetNeutralType())
                {
                    case NeutralType.Chest:
                        unit = unit + (Chest)neutral;
                        break;

                    case NeutralType.Trap:
                        unit = unit - (Trap)neutral;
                        break;

                    case NeutralType.Altar:
                        unit = unit * (Altar)neutral;
                        break;

                    case NeutralType.Source:
                        unit = unit ^ (EnergySource)neutral;
                        break;
                }

                logger.Log(new LogEvent(
                    "INFO",
                    "ENV",
                    $"Unit {unit.ID} interacted with {neutral.GetNeutralType()}. " +
                    $"HP: {oldHealth} -> {unit.Health.Current}, " +
                    $"Resources: {oldResources} -> {unit.CollectResources}, " +
                    $"Damage: {oldDamage} -> {unit.Attack.Damage}, " +
                    $"Range: {oldRange} -> {unit.AttackRange.Current}, " +
                    $"Speed: {oldSpeed} -> {unit.MoveSpeed.Current}"
                ));

                if (oldHealth > 0 && unit.Health.IsDead())
                {
                    logger.Log(new LogEvent(
                        "ALERT",
                        "ENV",
                        $"Unit {unit.ID} died from {neutral.GetNeutralType()}"
                    ));
                }

                RemoveNeutral(neutral);
            }

        }

        public void AttackUnit(int attackerId, int targetId)
        {
            Unit unitAttack = gameField.UnitById(attackerId);
            Unit unitDefense = gameField.UnitById(targetId);
            if (unitAttack == null)
            {
                throw new ArgumentNullException(nameof(unitAttack));
            }
            if (unitDefense == null)
            {
                throw new ArgumentNullException(nameof(unitDefense));
            }
            if (ReferenceEquals(unitAttack, unitDefense))
            {
                throw new InvalidOperationException("Unit cannot attack itself");
            }

            if (!ReferenceEquals(gameField.GetUnit(unitAttack.X, unitAttack.Y), unitAttack))
            {
                throw new InvalidOperationException("Attacker is not on the field");
            }

            if (!ReferenceEquals(gameField.GetUnit(unitDefense.X, unitDefense.Y), unitDefense))
            {
                throw new InvalidOperationException("Defender is not on the field");
            }

            if (unitAttack.Health.IsDead())
            {
                throw new InvalidOperationException("Dead unit cannot attack");
            }

            if (unitDefense.Health.IsDead())
            {
                throw new InvalidOperationException("Target unit is already dead");
            }

            int distance = Math.Abs(unitAttack.X - unitDefense.X) + Math.Abs(unitAttack.Y - unitDefense.Y);
            if (distance > unitAttack.AttackRange.Current)
            {
                throw new InvalidOperationException("Target is out of attack range");
            }

            int damage = unitAttack.Attack.CalculateDamage(unitDefense.Armor, new DamageResist(unitDefense.EffectiveDamageResist));
            unitDefense.TakeDamage(damage);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "COMBAT",
                                     $"Unit {attackerId} attacked unit {targetId}, " +
                                    $"damage: {damage}, remaining HP: {unitDefense.Health.Current}"
                                    ));

            if (unitDefense.Health.IsDead())
            {
                logger.Log(new LogEvent(
                    "ALERT",
                    "COMBAT",
                    $"Unit {targetId} died"
                ));
            }
        }

        public void AttackBase(int attackerId, int baseId)
        {
            Unit unit = gameField.UnitById(attackerId);
            Base gameBase = gameField.BaseById(baseId);
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }
            if (gameBase == null)
            {
                throw new ArgumentNullException(nameof(gameBase));
            }
            if (!ReferenceEquals(gameField.GetUnit(unit.X, unit.Y), unit))
            {
                throw new InvalidOperationException("Unit does not exist on the field");
            }
            if (!ReferenceEquals(gameField.GetBase(gameBase.X, gameBase.Y), gameBase))
            {
                throw new InvalidOperationException("Base does not exist on the field");
            }

            if (unit.Health.IsDead())
            {
                throw new InvalidOperationException("Dead unit cannot attack");
            }

            if (gameBase.Health.IsDead())
            {
                throw new InvalidOperationException("Base is already destroyed");
            }

            int distance = Math.Abs(unit.X - gameBase.X) + Math.Abs(unit.Y - gameBase.Y);
            if (distance > unit.AttackRange.Current)
            {
                throw new InvalidOperationException("Targer is out of attack range");
            }
            int damage = unit.Attack.CalculateDamage(new Armor(0), gameBase.DefenseLevel);
            gameBase.TakeDamage(damage);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "COMBAT",
                                    $"Unit {attackerId} attacked base {baseId}, " +
                                    $"damage: {damage}, remaining HP: {gameBase.Health.Current}"
            ));

            if (gameBase.Health.IsDead())
            {
                logger.Log(new LogEvent(
                    "ALERT",
                    "COMBAT",
                    $"Base {baseId} destroyed"
                ));
            }
        }

        public void CreateNeutral(NeutralType type, int x, int y, int resources)
        {
            NeutralObjects neutral;

            switch (type)
            {
                case NeutralType.Chest:
                    if (resources <= 0)
                    {
                        throw new ArgumentException("Resources must be positive");
                    }
                    neutral = new Chest(x, y, resources);
                    break;
                case NeutralType.Altar:
                    neutral = new Altar(x, y);
                    break;
                case NeutralType.Trap:
                    neutral = new Trap(x, y);
                    break;
                case NeutralType.Source:
                    neutral = new EnergySource(x, y);
                    break;
                default:
                    throw new ArgumentException("Unknown neutral object type");
            }
            if (neutral == null)
            {
                throw new ArgumentNullException(nameof(neutral));
            }
            if (!gameField.IsCellValid(neutral.X, neutral.Y))
            {
                throw new InvalidOperationException("You can't create neutral object here");
            }

            gameField.AddNeutralObject(neutral, neutral.X, neutral.Y);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "ENV",
                                    $"Created neutral object {type} at ({x}, {y})"
            ));
        }

        public void RemoveNeutral(NeutralObjects neutral)
        {
            if (neutral == null)
            {
                throw new ArgumentNullException(nameof(neutral));
            }
            if (!ReferenceEquals(gameField.GetNeutral(neutral.X, neutral.Y), neutral))
            {
                throw new InvalidOperationException("Neutral object does not exist on the field");
            }
            gameField.RemoveNeutral(neutral);
        }

        public void HealUnit(int unitId, int amount)
        {
            Unit unit = gameField.UnitById(unitId);
            if (amount <= 0)
            {
                throw new ArgumentException("Heal must be positive");
            }

            if (unit.Health.IsDead())
            {
                throw new InvalidOperationException("Unit is dead");
            }

            unit.Health.Increase(amount);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "UNIT",
                                    $"Unit {unitId} healed. HP: {unit.Health.Current}/{unit.Health.Max}"
            ));
        }

        public void Research(int baseId, ResearchType type)
        {
            Base gameBase = gameField.BaseById(baseId);

            gameBase.Research(type);
            logger.Log(new LogEvent(
                                    "INFO",
                                    "BASE",
                                    $"Research completed: {type}. {gameBase}"
            ));
        }

        public string GetStats(string objectType, int id)
        {
            if (objectType == null)
            {
                throw new ArgumentNullException(nameof(objectType));
            }

            switch (objectType.ToLowerInvariant())
            {
                case "unit":
                    {
                        Unit unit = gameField.UnitById(id);

                        return
                            $"===== UNIT {unit.ID} =====\n" +
                            $"Type: {unit.GetUnitType()}\n" +
                            $"Position: ({unit.X}, {unit.Y})\n" +
                            $"Health: {unit.Health.Current}/{unit.Health.Max}\n" +
                            $"Armor: {unit.Armor.Current}\n" +
                            $"Attack: {unit.Attack.Damage}\n" +
                            $"Attack range: {unit.AttackRange.Current}\n" +
                            $"Attack speed: {unit.AttackSpeed.Current}\n" +
                            $"Damage resistance: {unit.DamageResist.Current}\n" +
                            $"Move speed: {unit.MoveSpeed.Current}";
                    }

                case "base":
                    {
                        Base gameBase = gameField.BaseById(id);

                        return
                            $"===== BASE {gameBase.ID} =====\n" +
                            $"Position: ({gameBase.X}, {gameBase.Y})\n" +
                            $"Health: {gameBase.Health.Current}/{gameBase.Health.Max}\n" +
                            $"Defense: {gameBase.DefenseLevel.Current}\n" +
                            $"Resources: {gameBase.Resources}\n" +
                            $"Max units: {gameBase.MaxUnits}";
                    }

                case "building":
                    {
                        Building building = gameField.BuildingById(id);

                        return
                            $"===== BUILDING {building.ID} =====\n" +
                            $"Type: {building.GetBuildingType()}\n" +
                            $"Position: ({building.X}, {building.Y})";
                    }

                case "field":
                    {
                        System.Text.StringBuilder stats =
                            new System.Text.StringBuilder();

                        stats.AppendLine("===== FIELD STATS =====");
                        stats.AppendLine($"Size: {gameField.Width}x{gameField.Height}");

                        stats.AppendLine();
                        stats.AppendLine($"UNITS ({gameField.UnitsCount()}):");

                        foreach (Unit unit in gameField)
                        {
                            stats.AppendLine(
                                $"  [{unit.ID}] {unit.GetUnitType()} " +
                                $"at ({unit.X},{unit.Y}), " +
                                $"HP: {unit.Health.Current}/{unit.Health.Max}");
                        }

                        stats.AppendLine();
                        stats.AppendLine($"BASES ({gameField.BasesCount()}):");

                        foreach (Base gameBase in gameField.GetBases())
                        {
                            stats.AppendLine(
                                $"  [{gameBase.ID}] at ({gameBase.X},{gameBase.Y})");

                            stats.AppendLine(
                                $"      HP: {gameBase.Health.Current}/{gameBase.Health.Max}, " +
                                $"Resources: {gameBase.Resources}, " +
                                $"Max units: {gameBase.MaxUnits}");

                            stats.AppendLine(
                                $"      ImprovedArmor: {gameBase.HasImprovedArmor}, " +
                                $"EfficientProduction: {gameBase.HasEfficientProduction}");
                        }

                        stats.AppendLine();
                        stats.AppendLine("BUILDINGS:");

                        int buildingCount = 0;

                        foreach (Building building in gameField.GetBuildings())
                        {
                            buildingCount++;

                            stats.AppendLine(
                                $"  [{building.ID}] {building.GetBuildingType()} " +
                                $"at ({building.X},{building.Y})");
                        }

                        stats.AppendLine($"Total buildings: {buildingCount}");

                        return stats.ToString();
                    }

                default:
                    throw new ArgumentException($"Unknown object type: {objectType}");
            }
        }

        public void DepositResources(int unitId, int baseId)
        {
            Unit unit = gameField.UnitById(unitId);
            Base gameBase = gameField.BaseById(baseId);

            if (!gameBase.IsUnitInBase(unit))
            {
                throw new InvalidOperationException("Unit does not belong to this base");
            }

            int distance = Math.Abs(unit.X - gameBase.X)
                         + Math.Abs(unit.Y - gameBase.Y);

            if (distance > 1)
            {
                throw new InvalidOperationException("Unit must be next to the base");
            }

            if (unit.CollectResources <= 0)
            {
                throw new InvalidOperationException("Unit has no resources");
            }

            unit.Notify(new UnitEvent(unit, UnitEventType.Resources));
        }

        public void SetFormat(FormatType type)
        {
            switch (type)
            {
                case FormatType.Csv:
                    logger.SetFormatter(new CsvFormatter());
                    break;
                case FormatType.Text:
                    logger.SetFormatter(new TextFormatter());
                    break;
                case FormatType.Json:
                    logger.SetFormatter(new JsonFormatter());
                    break;
            }
        }

        public void SetLogger(string type, string filePath)
        { 
            logger.SetLogger(type, filePath);
        }

        public void Log(string level, string source, string message)
        {
            logger.Log(new LogEvent(level, source, message));
        }
    }
}
