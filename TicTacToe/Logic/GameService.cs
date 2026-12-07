using NoughtsCrosses.Data;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;


public class GameService
{
    private readonly IUserRepository _users;
    private readonly IGameHistoryRepository _history;
    private readonly IRatingStrategy _rating;

    public GameService(IUserRepository users, IGameHistoryRepository history, IRatingStrategy rating)
    {
        _users = users;
        _history = history;
        _rating = rating;
    }

   public TicTacToeGame CreateGame(User user, BotDifficulty difficulty, Mark humanMark, IMoveProvider moveProvider)
{
    Mark botMark = humanMark.Opposite();

    Player human = new HumanPlayer(user.Username, humanMark, moveProvider);
    Player bot = difficulty == BotDifficulty.Hard
        ? new SmartBot(botMark)
        : new RandomBot(botMark);

    // Першими завжди ходять хрестики (X).
    return humanMark == Mark.X
        ? new TicTacToeGame(human, bot)
        : new TicTacToeGame(bot, human);
}
public Mark TossCoin() => Random.Shared.Next(2) == 0 ? Mark.X : Mark.O;
    public GameRecord CompleteGame(User user, BotDifficulty difficulty, GameOutcome outcome)
    {
        GameResult result = outcome.IsDraw ? GameResult.Draw
                          : outcome.Winner is HumanPlayer ? GameResult.Win
                          : GameResult.Loss;

        int before = user.Rating;
        user.ApplyRatingChange(_rating.Calculate(result, difficulty));
        _users.Update(user);

        var record = new GameRecord(user.Id, difficulty, result,
                                    user.Rating - before, user.Rating, DateTime.Now);
        _history.Add(record);
        return record;
    }
}


