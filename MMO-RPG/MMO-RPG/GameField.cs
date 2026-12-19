using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace MMO_RPG
{
    class GameField : IEnumerable<Unit>, IObserver
    {
        private int width;
        private int height;
        private int maxUnits;
        private int maxBases;
        private int maxBuildings;
        private List<Unit> units;
        private List<Base> bases;
        private List<Building> buildings;
        private List<NeutralObjects> objects;
        private int nextUnitId = 0;
        private int nextBaseId = 0;
        private int nextBuildingId = 0;
        public TerrainMap TerrainMap
        {
            get; private set;
        }
        public int Width
        {
            get;
        }
        public int Height
        {
            get;
        }

        public bool IsFull {
            get
            {
                return units.Count >= maxUnits;
            }
        }

        public GameField(int width, int height, int maxUnits, int maxBases, int maxBuildings)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentException("Size must be positive");
            }
            if (maxUnits <= 0)
            {
                throw new ArgumentException("Count of units must be positive");
            }
            if (maxBases <= 0)
            {
                throw new ArgumentException("Count of bases must be positive");
            }
            this.width = width;
            this.height = height;
            this.maxUnits = maxUnits;
            this.maxBases = maxBases;
            this.maxBuildings = maxBuildings;

            Width = width;
            Height = height;

            units = new List<Unit>();
            bases = new List<Base>();
            buildings = new List<Building>();
            objects = new List<NeutralObjects>();
            TerrainMap = new TerrainMap(width, height);
        }

        public GameField(GameField other) : this(other.width, other.height, other.maxUnits, other.maxBases, other.maxBuildings)
        {
            TerrainMap = new TerrainMap(other.TerrainMap);
            Dictionary<Base, Base> baseCopies = new Dictionary<Base, Base>();
            

            foreach (Base oldBase in other.bases)
            {
                Base newBase = new Base(oldBase);
                AddBase(newBase, newBase.X, newBase.Y);
                newBase.SetId(oldBase.ID);
                baseCopies.Add(oldBase, newBase);
            }

            foreach (NeutralObjects oldObject in other.objects)
            {
                NeutralObjects newObject = oldObject.Clone();
                AddNeutralObject(newObject, newObject.X, newObject.Y);
            }

            foreach (Building oldBuilding in other.buildings)
            {
                Building newBuilding;

                switch (oldBuilding.GetBuildingType())
                {
                    case BuildingType.Wall:
                        newBuilding = new Wall(oldBuilding.X, oldBuilding.Y);
                        break;

                    case BuildingType.Tavern:
                        newBuilding = new Tavern(oldBuilding.X, oldBuilding.Y);
                        break;

                    case BuildingType.Fortress:
                        newBuilding = new Fortress(oldBuilding.X, oldBuilding.Y);
                        break;

                    default:
                        throw new InvalidOperationException("Unknown building type");
                }

                AddBuilding(newBuilding, newBuilding.X, newBuilding.Y);
                newBuilding.SetId(oldBuilding.ID);
            }

            foreach (Unit oldUnit in other.units)
            {
                Unit newUnit = oldUnit.Clone();
                AddUnit(newUnit, newUnit.X, newUnit.Y);
                newUnit.SetID(oldUnit.ID);
                foreach (Base oldBase in other.bases)
                {
                    if (oldBase.IsUnitInBase(oldUnit))
                    {
                        Base newBase = baseCopies[oldBase];
                        newBase.RegisterClonedUnit(newUnit);
                    }
                }
            }
            nextUnitId = other.nextUnitId;
            nextBaseId = other.nextBaseId;
            nextBuildingId = other.nextBuildingId;
        }

        public void AddUnit(Unit unit, int x, int y)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new ArgumentException(
                    "Coordinates must be between width and height");
            }

            if (units.Any(u => ReferenceEquals(u, unit)))
            {
                throw new InvalidOperationException(
                    "Unit already exists on this field");
            }

            if (GetUnit(x, y) != null || GetBase(x, y) != null)
            {
                throw new InvalidOperationException(
                    "Cell is already occupied");
            }

            if (units.Count >= maxUnits)
            {
                throw new InvalidOperationException(
                    "Maximum number of units reached");
            }

            unit.SetID(nextUnitId++);
            unit.Move(x, y);
            units.Add(unit);
            unit.Subscribe(this);
        }

        public Unit UnitById(int unitId)
        {
            foreach (Unit unit in units)
            {
                if (unit.ID == unitId)
                {
                    return unit;
                }
            }

            throw new ArgumentException($"Unit with ID {unitId} does not exist");
        }

        public Base BaseById(int baseId)
        {
            foreach (Base gameBase in bases)
            {
                if (gameBase.ID == baseId)
                {
                    return gameBase;
                }
            }

            throw new ArgumentException(
                $"Base with ID {baseId} does not exist");
        }

        public void AddBase(Base gameBase, int x, int y)
        {

            if (gameBase == null)
            {
                throw new ArgumentException(nameof(gameBase));
            }

            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new ArgumentException("Coordinates must be between width and height");
            }

            if (bases.Any(b => ReferenceEquals(b, gameBase)))
            {
                throw new InvalidOperationException("Base already exists on this field");
            }
            if (GetUnit(x, y) == null && GetBase(x, y) == null)
            {
                if (bases.Count >= maxBases)
                {
                    throw new InvalidOperationException("Maximum number of bases reached");
                }
                gameBase.SetId(nextBaseId++);
                bases.Add(gameBase);
            }
            else
            {
                throw new InvalidOperationException("Cell is already occupied");
            }
        }

        public void AddBuilding(Building building, int x, int y)
        {

            if (building == null)
            {
                throw new ArgumentException(nameof(building));
            }

            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new ArgumentException("Coordinates must be between width and height");
            }

            if (buildings.Any(b => ReferenceEquals(b, building)))
            {
                throw new InvalidOperationException("Building already exists on this field");
            }
            if (GetUnit(x, y) == null && GetBase(x, y) == null && GetBuilding(x, y) == null)
            {
                if (buildings.Count >= maxBuildings)
                {
                    throw new InvalidOperationException("Maximum number of bases reached");
                }
                building.SetId(nextBuildingId++);
                buildings.Add(building);
            }
            else
            {
                throw new InvalidOperationException("Cell is already occupied");
            }
        }

        public void AddNeutralObject(NeutralObjects neutralObject, int x, int y)
        {
            if (neutralObject == null)
            {
                throw new ArgumentNullException(nameof(neutralObject));
            }

            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new ArgumentException("Coordinates must be between width and height");
            }

            if (!IsCellValid(x, y) || GetNeutral(x, y) != null)
            {
                throw new InvalidOperationException("You can't place object here");
            }
            objects.Add(neutralObject);
        }

        public void RemoveUnit(Unit unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (!units.Remove(unit))
            {
                throw new InvalidOperationException("Unit doesn't exist");
            }
            unit.Unsubscribe(this);
        }

        public void RemoveBase(Base gameBase)
        {
            if (gameBase == null)
            {
                throw new ArgumentNullException(nameof(gameBase));
            }

            if (!bases.Remove(gameBase))
            {
                throw new InvalidOperationException("Base doesn't exist");
            }
            gameBase.UnsubscribeAll();
        }

        public void RemoveNeutral(NeutralObjects neutral)
        {
            if (neutral == null)
            {
                throw new ArgumentNullException(nameof(neutral));
            }

            if (!objects.Remove(neutral))
            {
                throw new InvalidOperationException("Neutral object doesn't exist");
            }

        }

        public int UnitsCount()
        {
            return units.Count;
        }
        public int BasesCount()
        {
            return bases.Count;
        }

        public bool IsEmpty()
        {
            return units.Count == 0 && bases.Count == 0;
        }

        public void Clear()
        {
            foreach(Unit unit in units)
            {
                unit.Unsubscribe(this);
            }
            units.Clear();
            bases.Clear();
            objects.Clear();
            buildings.Clear();
        }

        public GameField CloneField()
        {
            return new GameField(this);
            
        }

        public static GameField CreateByMoving(GameField other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            GameField newField = new GameField(
                other.width,
                other.height,
                other.maxUnits,
                other.maxBases,
                other.maxBuildings
            );

            newField.units = other.units;
            newField.bases = other.bases;
            newField.buildings = other.buildings;
            newField.objects = other.objects;
            newField.TerrainMap = other.TerrainMap;

            newField.nextUnitId = other.nextUnitId;
            newField.nextBaseId = other.nextBaseId;
            newField.nextBuildingId = other.nextBuildingId;

            other.units = new List<Unit>();
            other.bases = new List<Base>();
            other.buildings = new List<Building>();
            other.objects = new List<NeutralObjects>();
            other.TerrainMap = new TerrainMap(other.width, other.height);

            other.nextUnitId = 0;
            other.nextBaseId = 0;
            other.nextBuildingId = 0;

            foreach (Unit unit in newField.units)
            {
                unit.Unsubscribe(other);
                unit.Subscribe(newField);
            }

            return newField;
        }

        public Unit GetUnit(int x, int y)
        {
            foreach (Unit unit in units)
            {
                if (unit.X == x && unit.Y == y)
                {
                    return unit;
                }
            }
            return null;
        }

        public Unit GetUnit(int index)
        {
            if (index < 0 || index >= units.Count)
            {
                throw new ArgumentOutOfRangeException("Index out of range");
            }

            return units[index];
        }

        public Base GetBase(int x, int y)
        {
            foreach (Base gameBase in bases)
            {
                if (gameBase.X == x && gameBase.Y == y)
                {
                    return gameBase;
                }
            }
            return null;
        }

        public Base GetBase(int index)
        {
            if (index < 0 || index >= bases.Count)
            {
                throw new ArgumentOutOfRangeException("Index out of range");
            }

            return bases[index];
        }

        public Building GetBuilding(int x, int y)
        {
            foreach (Building building in buildings)
            {
                if (building.X == x && building.Y == y)
                {
                    return building;
                }
            }
            return null;
        }

        public Building GetBuilding(int index)
        {
            if (index < 0 || index >= buildings.Count)
            {
                throw new ArgumentOutOfRangeException("Index out of range");
            }

            return buildings[index];
        }

        public NeutralObjects GetNeutral(int x, int y)
        {
            foreach (NeutralObjects neutral in objects)
            {
                if (neutral.X == x && neutral.Y == y)
                {
                    return neutral;
                }
            }
            return null;
        }

        public NeutralObjects GetNeutral(int index)
        {
            if (index < 0 || index >= objects.Count)
            {
                throw new ArgumentOutOfRangeException("Index out of range");
            }

            return objects[index];
        }


        public void MoveUnit(Unit unit, int x, int y)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (!units.Contains(unit))
            {
                throw new InvalidOperationException("Unit doesn't exist on this field");
            }

            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new ArgumentException("Coordinates outside the field");
            }

            Unit otherUnit = GetUnit(x, y);

            if (otherUnit != null && !ReferenceEquals(unit, otherUnit))
            {
                throw new InvalidOperationException("Cell is already occupied");
            }

            if (GetBase(x, y) != null)
            {
                throw new InvalidOperationException("Cell is occupied by a base");
            }

            unit.Move(x, y);

        }

        public void MoveUnit(Unit unit, Direction direction)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (!units.Contains(unit))
            {
                throw new InvalidOperationException("Unit doesn't exist on this field");
            }

            int x = unit.X;
            int y = unit.Y;
            switch (direction)
            {
                case Direction.Left:
                    x = Math.Max(x - (int)unit.EffectiveSpeed, 0);
                    break;
                case Direction.Right:
                    x = Math.Min(x + (int)unit.EffectiveSpeed, width - 1);
                    break;
                case Direction.Up:
                    y = Math.Max(y - (int)unit.EffectiveSpeed, 0);
                    break;
                case Direction.Down:
                    y = Math.Min(y + (int)unit.EffectiveSpeed, height - 1);
                    break;
            }

            Unit otherUnit = GetUnit(x, y);

            if (otherUnit != null && !ReferenceEquals(unit, otherUnit))
            {
                throw new InvalidOperationException("Cell is already occupied");
            }

            if (GetBase(x, y) != null)
            {
                throw new InvalidOperationException("Cell is occupied by a base");
            }

            unit.Move(x, y);
        }

        public bool IsCellValid(int x, int y)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                return false;
            }
            if (GetBase(x, y) != null || GetUnit(x, y) != null || GetBuilding(x, y) != null)
            {
                return false;
            }
            return true;
        }

        public void FillWithUnits(IUnitFactory factory, int count)
        {

            if (factory == null)
            {
                throw new ArgumentException(nameof(factory));
            }

            if (count < 0)
            {
                throw new ArgumentException(nameof(count));
            }
            int coordX = 0;
            int coordY = 0;
            while (count != 0)
            {

                if (coordX >= width)
                {
                    coordX = 0;
                    coordY++;
                }

                if (coordX < 0 || coordY < 0 || coordY >= height)
                {
                    throw new InvalidOperationException("Too many units for this size of field");
                }

                if (GetUnit(coordX, coordY) == null)
                {
                    Unit unit = factory.CreateUnit(coordX, coordY);

                    AddUnit(unit, coordX, coordY);
                    count--;
                }

                coordX++;

            }
        }

        public List<int> NewCoordinates(Unit unit, Direction direction)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }
            int speed = (int)unit.EffectiveSpeed;
            int x = unit.X;
            int y = unit.Y;
            switch (direction)
            {
                case Direction.Left:
                    x = Math.Max(x - speed, 0);
                    break;
                case Direction.Right:
                    x = Math.Min(x + speed, width - 1);
                    break;
                case Direction.Up:
                    y = Math.Max(y - speed, 0);
                    break;
                case Direction.Down:
                    y = Math.Min(y + speed, height - 1);
                    break;
            }
            return new List<int> { x, y };
        }

        public IEnumerator<Unit> GetEnumerator()
        {
            foreach(Unit unit in units.ToArray())
            {
                yield return unit;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IEnumerable<Base> GetBases()
        {
            foreach (Base gameBase in bases.ToArray())
            {
                yield return gameBase;
            }
        }

        public IEnumerable<Building> GetBuildings()
        {
            foreach (Building building in buildings)
            {
                yield return building;
            }
        }

        public void OnUnitEvent(UnitEvent unitEvent)
        {
            if (unitEvent.Type == UnitEventType.Died)
            {
                if (units.Contains(unitEvent.Unit))
                {
                    RemoveUnit(unitEvent.Unit);
                }
            }
        }

        public Building BuildingById(int buildingId)
        {
            foreach (Building building in buildings)
            {
                if (building.ID == buildingId)
                {
                    return building;
                }
                    
            }
            throw new ArgumentException($"Building with ID {buildingId} does not exist");
        }

        public int GetMaxUnits()
        {
            return maxUnits;
        }

        public int GetMaxBases()
        {
            return maxBases;
        }

        public int GetMaxBuildings()
        {
            return maxBuildings;
        }

        public int GetNextUnitId()
        {
            return nextUnitId;
        }

        public int GetNextBaseId()
        {
            return nextBaseId;
        }

        public int GetNextBuildingId()
        {
            return nextBuildingId;
        }

        public int NeutralCount()
        {
            return objects.Count;
        }

        public int BuildingsCount()
        {
            return buildings.Count;
        }

        public void SetNextUnitId(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("ID cannot be negative");
            }
            nextUnitId = id;
        }

        public void SetNextBaseId(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("ID cannot be negative");
            }
            nextBaseId = id;
        }

        public void SetNextBuildingId(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("ID cannot be negative");
            }
            nextBuildingId = id;
        }
    }
}
