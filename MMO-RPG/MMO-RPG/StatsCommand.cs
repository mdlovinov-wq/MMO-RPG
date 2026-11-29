using System;

namespace MMO_RPG
{
    internal class StatsCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly string objectType;
        private readonly int id;
        public StatsCommand(IGameFacade facade, string objectType, int id)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
            this.objectType = objectType;
            this.id = id;
        }

        public string Execute()
        {
            return facade.GetStats(objectType, id);
        }
    }
}
