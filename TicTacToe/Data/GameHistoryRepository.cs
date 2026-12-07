using NoughtsCrosses.Models;

namespace NoughtsCrosses.Data;

public class GameHistoryRepository : IGameHistoryRepository
{
    private readonly FakeDatabase _db;

    public GameHistoryRepository(FakeDatabase db) => _db = db;

    public void Add(GameRecord record)
    {
        _db.Games.Add(record);
        _db.Save();
    }

    public IReadOnlyList<GameRecord> GetByUser(int userId) =>
        _db.Games.Where(g => g.UserId == userId)
                 .OrderByDescending(g => g.PlayedAt)
                 .ToList();
}


