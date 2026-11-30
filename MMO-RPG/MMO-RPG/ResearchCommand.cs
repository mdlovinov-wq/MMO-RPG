using System;

namespace MMO_RPG
{
    internal class ResearchCommand : ICommand
    {

        private readonly IGameFacade facade;
        private readonly ResearchType type;
        private readonly int baseId;

        public ResearchCommand(IGameFacade facade, ResearchType type, int baseId)
        {
            if (facade == null)
            {
                throw new ArgumentNullException(nameof(facade));
            }
            this.facade = facade;
            this.type = type;
            this.baseId = baseId;
        }

        public string Execute()
        {
            facade.Research(baseId, type);
            return $"{type} was researched";
        }
    }
}
