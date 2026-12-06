using System;

namespace MMO_RPG
{
    internal class FormatCommand : ICommand
    {
        private readonly FormatType type;
        private readonly IGameFacade facade;

        public FormatCommand(FormatType type, IGameFacade facade)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.type = type;
        }
        public string Execute()
        {
            facade.SetFormat(type);
            return $"A new logging format was established: {type}";
        }
    }
}
