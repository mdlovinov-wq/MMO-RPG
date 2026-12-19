using System;

namespace MMO_RPG
{
    internal interface IGameFacade
    {

        Unit CreateUnit(UnitType type, int baseId, int x, int y);
        void MoveUnit(int unitId, Direction direction);
        void AttackUnit(int attackerId, int targetId);
        void AttackBase(int attackerId, int baseId);
        void CreateNeutral(NeutralType type, int x, int y, int resources = 0);
        void HealUnit(int unitId, int amount);
        void BuildBuilding(BuildingType type, int x, int y, int maxUnits = 0);
        void Research(int baseId, ResearchType type);
        string GetStats(string objectType, int id);
        string ProcessInput(string input);
        void DepositResources(int unitId, int baseId);
        void SetFormat(FormatType type);
        void SetLogger(string type, string filePath);
        void SaveGame(string path);
        void LoadGame(string path);
        GameField GetGameField();
    }
}
