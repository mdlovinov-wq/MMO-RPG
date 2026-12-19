using System;

namespace MMO_RPG
{
    internal class GameFacade : IGameFacade
    {

        private readonly GameMediator mediator;
        private readonly Handler handler;

        public GameFacade(GameField field)
        {
            if (field == null)
            {
                throw new ArgumentNullException(nameof(field));
            }

            mediator = new GameMediator(field);
            handler = new CreateUnitHandler(this);
            handler.SetNext(new MoveHandler(this))
                   .SetNext(new AttackHandler(this))
                   .SetNext(new BuildHandler(this))
                   .SetNext(new NeutralHandler(this))
                   .SetNext(new HealHandler(this))
                   .SetNext(new ResearchHandler(this))
                   .SetNext(new DepositHandler(this))
                   .SetNext(new StatsHandler(this))
                   .SetNext(new LoggerHandler(this))
                   .SetNext(new SaveHandler(this))
                   .SetNext(new LoadHandler(this));
        }

        public Unit CreateUnit(UnitType type, int baseId, int x, int y)
        {
            return mediator.CreateUnit(type, baseId, x, y);
        }

        public void MoveUnit(int unitId, Direction direction)
        {
            mediator.MoveUnit(unitId, direction);
        }

        public void AttackUnit(int attackerId, int targetId)
        {
            mediator.AttackUnit(attackerId, targetId);
        }

        public void AttackBase(int attackerId, int baseId)
        {
            mediator.AttackBase(attackerId, baseId);
        }

        public void CreateNeutral(NeutralType type, int x, int y, int resources = 0)
        {
            mediator.CreateNeutral(type, x, y, resources);
        }
        
        public void HealUnit(int unitId, int amount)
        {
            mediator.HealUnit(unitId, amount);
        }

        public void BuildBuilding(BuildingType type, int x, int y, int maxUnits = 0)
        {
            mediator.BuildBuilding(x, y, type, maxUnits);
        }

        public void Research(int baseId, ResearchType type)
        {
            mediator.Research(baseId, type);
        }

        public string GetStats(string objectType, int id)
        {
            return mediator.GetStats(objectType, id);
        }

        public string ProcessInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Command cannot be empty");
            }
                

            mediator.Log("INFO", "USER", $"Command: {input}");

            try
            {
                ICommand command = handler.Handle(input);
                return command.Execute();
            }
            catch (Exception ex)
            {
                mediator.Log("ERROR", "USER", $"Command failed: {input}. Reason: {ex.Message}");

                throw;
            }
        }

        public void DepositResources(int unitId, int baseId)
        {
            mediator.DepositResources(unitId, baseId);
        }

        public void SetFormat(FormatType type)
        {
            mediator.SetFormat(type);
        }

        public void SetLogger(string type, string filePath = null)
        {
            mediator.SetLogger(type, filePath);
        }

        public void SaveGame(string path)
        {
            mediator.SaveGame(path);
        }

        public void LoadGame(string path)
        {
            mediator.LoadGame(path);
        }

        public GameField GetGameField()
        {
            return mediator.GetGameField();
        }
    }
}
