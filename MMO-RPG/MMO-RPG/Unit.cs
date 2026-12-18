using System;
using System.Collections.Generic;
using System.Security.Policy;


namespace MMO_RPG
{
    abstract class Unit : IObservable
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public Health Health { get; protected set; }
        public Armor Armor { get; protected set; }
        public Attack Attack { get; protected set; }

        public AttackRange AttackRange { get; protected set; }
        public AttackSpeed AttackSpeed { get; protected set; }

        public DamageResist DamageResist { get; protected set; }
        public MoveSpeed MoveSpeed { get; protected set; }

        public double TerrainDefenseBonus { get; private set; }
        public double TerrainSpeedBonus { get; private set; }
        public int CollectResources { get; private set; }
        public int ID { get; private set; }

        protected Unit(int x, int y, Health health, Armor armor, Attack attack,
            AttackRange attackRange, AttackSpeed attackSpeed, DamageResist damageResist, 
            MoveSpeed moveSpeed)
        {
            X = x;
            Y = y;
            Health = health;
            Armor = armor;
            Attack = attack;
            AttackRange = attackRange;
            AttackSpeed = attackSpeed;
            DamageResist = damageResist;
            MoveSpeed = moveSpeed;
            TerrainDefenseBonus = 0;
            TerrainSpeedBonus = 1;
            CollectResources = 0;
        }

        protected Unit(Unit other)
        {
            X = other.X;
            Y = other.Y;

            Health = new Health(other.Health);
            Armor = new Armor(other.Armor);
            Attack = new Attack(other.Attack);
            AttackRange = new AttackRange(other.AttackRange);
            AttackSpeed = new AttackSpeed(other.AttackSpeed);
            DamageResist = new DamageResist(other.DamageResist);
            MoveSpeed = new MoveSpeed(other.MoveSpeed);
            TerrainDefenseBonus = other.TerrainDefenseBonus;
            CollectResources = other.CollectResources;
            TerrainSpeedBonus = other.TerrainSpeedBonus;
        }

        internal virtual void Move(int x, int y)
        {
            X = x;
            Y = y; 
        }

        public abstract Unit Clone();

        public abstract UnitType GetUnitType();

        internal virtual void SetTerrainDefenseBonus(double bonus)
        {
            if (double.IsNaN(bonus) || double.IsInfinity(bonus))
            {
                throw new ArgumentOutOfRangeException(nameof(bonus));
            }

            TerrainDefenseBonus = bonus;
        }

        public double EffectiveDamageResist
        {
            get
            {
                double result = DamageResist.Current + TerrainDefenseBonus;
                if (result < 0)
                {
                    return 0;
                }
                if (result > 100)
                {
                    return 100;
                }
                return result;
            }
        }

        internal virtual void SetTerrainSpeedBonus(double bonus)
        {
            if (double.IsNaN(bonus) || double.IsInfinity(bonus))
            {
                throw new ArgumentOutOfRangeException(nameof(bonus));
            }

            TerrainSpeedBonus = bonus;
        }

        public double EffectiveSpeed
        {
            get
            {
                double result = MoveSpeed.Current * TerrainSpeedBonus;
                if (result < 0)
                {
                    return 0;
                }
                if (result > 5)
                {
                    return 5;
                }
                return result;
            }
        }

        private readonly List<IObserver> observers = new List<IObserver>();
        public void Subscribe(IObserver observer)
        {
            if (observer == null)
            {
                throw new ArgumentNullException(nameof(observer));
            }
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void Unsubscribe(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify(UnitEvent unitEvent)
        {
            foreach (IObserver observer in observers.ToArray())
            {
                observer.OnUnitEvent(unitEvent);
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

            Notify(new UnitEvent(this, UnitEventType.Damaged));
            if (Health.IsDead())
            {
                Notify(new UnitEvent(this, UnitEventType.Died));
            }
        }

        public void IncreaseResources(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentNullException(nameof(amount));
            }
            CollectResources += amount;
        }

        public int TakeResources()
        {
            int collect = CollectResources;
            CollectResources = 0;
            return collect;
        }

        public void MaxHealth()
        {
            Health.MakeHealthMax();
        }

        public void SetID(int id)
        {
            ID = id;
        }

        internal void IncreaseArmor(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            Armor = new Armor(Armor.Current + amount);
        }

        public override string ToString()
        {
            return $"Unit {ID}: {GetUnitType()}, " +
                   $"Position: ({X}, {Y}), " +
                   $"HP: {Health.Current}/{Health.Max}, " +
                   $"Armor: {Armor.Current}";
        }

        public void RestoreFromData(UnitData data)
        {
            Health = new Health(data.MaxHealth);
            Health.Decrease(data.MaxHealth - data.CurrentHealth);

            Armor = new Armor(data.CurrentArmor);
            Attack = new Attack(data.Damage);
            AttackRange = new AttackRange(data.CurrentAttackRange);
            AttackSpeed = new AttackSpeed(data.CurrentAttackSpeed);
            DamageResist = new DamageResist(data.CurrentDamageResist);
            MoveSpeed = new MoveSpeed(data.CurrentMoveSpeed);

            TerrainDefenseBonus = data.TerrainDefenseBonus;
            TerrainSpeedBonus = data.TerrainSpeedBonus;
            CollectResources = data.CollectResources;
            ID = data.ID;
        }
    }
}
