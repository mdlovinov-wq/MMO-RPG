using System;

namespace MMO_RPG
{
    internal class MoveCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly int id;
        private readonly Direction direction;

        public MoveCommand(IGameFacade facade, int id, Direction direction)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
            this.id = id;
            this.direction = direction;
        }

        public string Execute()
        {
            facade.MoveUnit(id, direction);

            return $"Unit {id} moved {direction}";
        }

    }
}
