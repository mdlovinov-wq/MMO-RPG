using System;

namespace MMO_RPG
{
    internal class NeutralCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly NeutralType type;
        private readonly int x, y, resources;

        public NeutralCommand(IGameFacade facade, NeutralType type, int x, int y, int resources=0)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }

            this.facade = facade;
            this.type = type;
            this.x = x;
            this.y = y;
            this.resources = resources;
        }

        public string Execute()
        {
            facade.CreateNeutral(type, x, y, resources);
            return $"Neutral object {type} was created";
        }
    }
}
