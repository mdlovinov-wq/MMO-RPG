using System;

namespace MMO_RPG
{
    internal class GameFacade : IGameFacade
    {

        private readonly GameMediator mediator;

        public GameFacade(GameField field)
        {
            if (field == null)
            {
                throw new ArgumentNullException(nameof(field));
            }

            mediator = new GameMediator(field);
        }

        public Unit CreateUnit(UnitType type, int baseId, int x, int y)
        {
            return mediator.CreateUnit(type, baseId, x, y);
        }

        public void MoveUnit(int unitId, Direction direction)
        {
            mediator.MoveUnit(unitId, direction);
        }

        public void AttackUnit(int attackerId, int targetId)
        {
            mediator.AttackUnit(attackerId, targetId);
        }

        public void AttackBase(int attackerId, int baseId)
        {
            mediator.AttackBase(attackerId, baseId);
        }

        public void CreateNeutral(NeutralType type, int x, int y, int resources = 0)
        {
            mediator.CreateNeutral(type, x, y, resources);
        }
        
        public void HealUnit(int unitId, int amount)
        {
            mediator.HealUnit(unitId, amount);
        }

        public void BuildBuilding(BuildingType type, int x, int y, int maxUnits = 0)
        {
            mediator.BuildBuilding(x, y, type, maxUnits);
        }

        public void Research()
        {
            throw new NotImplementedException();
        }

        public void ProduceUnit(int unitId)
        {
            throw new NotImplementedException();
        }

        public void GetStats()
        {
            throw new NotImplementedException();
        }
    }
}
