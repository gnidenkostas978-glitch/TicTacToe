using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;

public interface IRatingStrategy
{
    int Calculate(GameResult result, BotDifficulty difficulty);
}

public class SimpleRatingStrategy : IRatingStrategy
{
    public int Calculate(GameResult result, BotDifficulty difficulty) => (difficulty, result) switch
    {
        (BotDifficulty.Easy, GameResult.Win) => 10,
        (BotDifficulty.Easy, GameResult.Draw) => 2,
        (BotDifficulty.Easy, GameResult.Loss) => -10,
        (BotDifficulty.Hard, GameResult.Win) => 30,
        (BotDifficulty.Hard, GameResult.Draw) => 10,
        (BotDifficulty.Hard, GameResult.Loss) => -5,
        _ => 0
    };
}


