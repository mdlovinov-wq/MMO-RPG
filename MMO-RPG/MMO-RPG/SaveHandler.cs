using System;
namespace MMO_RPG
{
    internal class SaveHandler : Handler
    {
        private readonly IGameFacade facade;

        public SaveHandler(IGameFacade facade)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
        }
        public override ICommand Handle(string input)
        {
            string[] parts = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 ||
                !parts[0].Equals("save", StringComparison.OrdinalIgnoreCase))
            {
                return PassToNext(input);
            }
            if (parts.Length != 2)
            {
                throw new ArgumentException("Usage: save <file path>");
            }
            string path = parts[1];
            return new SaveCommand(facade, path);
        }
    }
}
