using NoughtsCrosses.Data;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;


public class StatisticsService
{
    private readonly IUserRepository _users;
    private readonly IGameHistoryRepository _history;

    public StatisticsService(IUserRepository users, IGameHistoryRepository history)
    {
        _users = users;
        _history = history;
    }

    public IReadOnlyList<GameRecord> GetHistory(User user) => _history.GetByUser(user.Id);

    public IReadOnlyList<User> GetLeaderboard(int count = 10) => _users.GetTop(count);
}


