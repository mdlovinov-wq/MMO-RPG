using System;

namespace MMO_RPG
{
    internal class LoggerCommand : ICommand
    {
        private readonly string logType;
        private readonly string filePath;
        private readonly IGameFacade facade;

        public LoggerCommand(IGameFacade facade,
            string logType, string filePath = null)
        {
            this.facade = facade ?? throw new ArgumentNullException(nameof(facade));
            this.logType = logType;
            this.filePath = filePath;
        }
        public string Execute()
        {
            facade.SetLogger(logType, filePath);
            return $"A new logger was established: {logType}";
        }
    }
}
