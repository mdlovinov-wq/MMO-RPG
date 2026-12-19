using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMO_RPG
{
    internal class SaveCommand : ICommand
    {
        private readonly IGameFacade facade;
        private readonly string path;
        public SaveCommand(IGameFacade facade, string path)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.path = path;
        }
        public string Execute()
        {
            facade.SaveGame(path);
            return $"Game was saved in: {path}";
        }
    }
}
