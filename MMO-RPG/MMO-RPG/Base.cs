using System;
using System.Collections.Generic;

namespace MMO_RPG
{
    internal class Base : Building, IObserver
    {

        private readonly List<Unit> units = new List<Unit>();

        public Health Health {
            get;
            private set;
        }

        public DamageResist DefenseLevel
        {
            get;
            private set;
        }

        public int MaxUnits { get; private set; }

        public int Resources { get; private set; }

        public bool HasEfficientProduction { get; private set; }

        public bool HasImprovedArmor { get; private set; }

        public Base(int x, int y, int maxUnits, Health initHealth, DamageResist defenseLevel, int resources) : base(x, y)
        {
            if (x < 0 || y < 0)
                throw new ArgumentOutOfRangeException(nameof(x), "Coordinates cannot be negative");

            if (maxUnits <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxUnits), "MaxUnits must be positive");

            if (resources < 0)
                throw new ArgumentOutOfRangeException(nameof(resources), "Resources cannot be negative");
            if (initHealth == null)
            {
                throw new ArgumentNullException(nameof(initHealth));
            }
            if (defenseLevel == null)
            {
                throw new ArgumentNullException(nameof(defenseLevel));
            }
            MaxUnits = maxUnits;
            Resources = resources;

            Health = new Health(initHealth);
            DefenseLevel = new DamageResist(defenseLevel);
        }

        public Base(Base other) : base(other.X, other.Y)
        {

            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }
            MaxUnits = other.MaxUnits;
            Resources = other.Resources;
            Health = new Health(other.Health);
            DefenseLevel = new DamageResist(other.DefenseLevel);
            HasEfficientProduction = other.HasEfficientProduction;
            HasImprovedArmor = other.HasImprovedArmor;
        }

        public Unit CreateUnit(IUnitFactory factory, int x, int y)
        {
            if (factory == null)
            { 
                throw new ArgumentNullException(nameof(factory)); 
            }

            int cost = HasEfficientProduction ? 2 : 3;

            if (Resources < cost)
            {
                throw new InvalidOperationException("Not enough resources for creating");
            }
                

            if (units.Count >= MaxUnits)
            {
                throw new InvalidOperationException("Limit of units has been reached");
            }
                

            Unit unit = factory.CreateUnit(x, y);
            if (HasImprovedArmor)
            {
                unit.IncreaseArmor(2);
            }

            units.Add(unit);
            unit.Subscribe(this);
            unit.Notify(new UnitEvent(unit, UnitEventType.Created));

            Resources -= cost;

            return unit;
        }

        public void RestoreUnit(Unit unit)
        {
            if (unit == null)
            { 
                throw new ArgumentNullException(nameof(unit)); 
            }

            if (units.Count >= MaxUnits)
            {
                throw new InvalidOperationException("Limit of units has been reached");

            }
            if (units.Contains(unit))
            {
                throw new InvalidOperationException("Unit already belongs to this base");
            }
                
            units.Add(unit);
            unit.Subscribe(this);
        }

        public void RegisterClonedUnit(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            if (units.Count >= MaxUnits)
                throw new InvalidOperationException("Unit limit reached");

            if (units.Contains(unit))
                throw new InvalidOperationException("Unit already registered");

            units.Add(unit);
            unit.Subscribe(this);
        }

        public void IncreaseResources(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException("Count of amount new resources must be positive");
            }
            Resources += amount;
        }

        public void OnUnitEvent(UnitEvent unitEvent)
        {
            switch (unitEvent.Type)
            {
                case UnitEventType.Created:
                    Console.WriteLine("[Observer] Unit created");
                    break;

                case UnitEventType.Damaged:
                    Console.WriteLine("[Observer] Unit damaged");
                    break;

                case UnitEventType.Died:
                    units.Remove(unitEvent.Unit);
                    unitEvent.Unit.Unsubscribe(this);
                    Console.WriteLine("[Observer] Unit died");
                    break;

                case UnitEventType.Resources:
                    Resources += unitEvent.Unit.TakeResources();
                    Console.WriteLine("[Observer] Resources delivered to base");
                    break;
            }
        }

        public void UnsubscribeAll()
        {
            foreach (Unit unit in units)
            {
                unit.Unsubscribe(this);
            }
        }

        public void Research(ResearchType type)
        {
            const int researchCost = 5;

            switch (type)
            {
                case ResearchType.EfficientProduction:
                    if (HasEfficientProduction)
                    {
                        throw new InvalidOperationException("Efficient production already researched");
                    }
                    break;

                case ResearchType.ImprovedArmor:
                    if (HasImprovedArmor)
                    {
                        throw new InvalidOperationException("Improved armor already researched");
                    }
                    break;

                default:
                    throw new ArgumentException("Unknown research type");
            }

            if (Resources < researchCost)
            {
                throw new InvalidOperationException("Not enough resources for research");
            }
            Resources -= researchCost;

            switch (type)
            {
                case ResearchType.EfficientProduction:
                    HasEfficientProduction = true;
                    break;

                case ResearchType.ImprovedArmor:
                    HasImprovedArmor = true;
                    break;
            }
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentNullException(nameof(damage));
            }

            if (Health.IsDead())
            {
                return;
            }

            Health.Decrease(damage);
        }

        public bool IsUnitInBase(Unit unit)
        {
            return units.Contains(unit);
        }

        public override BuildingType GetBuildingType()
        {
            return BuildingType.Base;
        }

        public override string ToString()
        {
            return $"Base {ID}, " +
                   $"Position: ({X}, {Y}), " +
                   $"HP: {Health.Current}/{Health.Max}, " +
                   $"Resources: {Resources}, " +
                   $"Units: {units.Count}/{MaxUnits}";
        }

        public void RestoreUpgrades(bool efficientProduction, bool improvedArmor)
        {
            HasEfficientProduction = efficientProduction;
            HasImprovedArmor = improvedArmor;
        }
    }
}
