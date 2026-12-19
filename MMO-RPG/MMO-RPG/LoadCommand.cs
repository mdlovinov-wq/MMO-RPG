using System;

namespace MMO_RPG
{
    internal class LoadCommand : ICommand
    {
        private readonly IGameFacade facade;
        private readonly string path;
        public LoadCommand(IGameFacade facade, string path)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.path = path;
        }
        public string Execute()
        {
            facade.LoadGame(path);
            return $"Game was loaded from: {path}";
        }
    }
}
