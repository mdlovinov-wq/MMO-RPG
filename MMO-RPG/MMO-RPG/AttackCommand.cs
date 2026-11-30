using System;

namespace MMO_RPG
{
    internal class AttackCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly int attackerId;
        private readonly int targetId;
        private readonly TargetType type;

        public AttackCommand(IGameFacade facade, int attackerId, int targetId, TargetType type)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
            this.attackerId = attackerId;
            this.targetId = targetId;
            this.type = type;
        }

        public string Execute(string input)
        {
            if (type == TargetType.Unit)
            {
                facade.AttackUnit(attackerId, targetId);
                return $"Unit {attackerId} damaged unit {targetId}";
            }
            else
            {
                facade.AttackBase(attackerId, targetId);
                return $"Unit {attackerId} damaged base {targetId}";
            }
        }

    }
}
