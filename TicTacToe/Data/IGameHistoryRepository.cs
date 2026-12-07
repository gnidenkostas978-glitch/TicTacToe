using NoughtsCrosses.Models;

namespace NoughtsCrosses.Data;

public interface IGameHistoryRepository
{
    void Add(GameRecord record);
    IReadOnlyList<GameRecord> GetByUser(int userId);
}


