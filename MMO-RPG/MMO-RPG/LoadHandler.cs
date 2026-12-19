using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMO_RPG
{
    internal class LoadHandler : Handler
    {
        private readonly IGameFacade facade;

        public LoadHandler(IGameFacade facade)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
        }
        public override ICommand Handle(string input)
        {
            string[] parts = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 ||
                !parts[0].Equals("load", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }
            if (parts.Length != 2)
            {
                throw new ArgumentException("Usage: load <file path>");
            }
            string path = parts[1];
            return new LoadCommand(facade, path);
        }
    }
}
