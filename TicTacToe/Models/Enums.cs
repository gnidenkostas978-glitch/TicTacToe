namespace NoughtsCrosses.Models;

public enum Mark { None, X, O }

public enum GameResult { Win, Loss, Draw }

public enum BotDifficulty { Easy, Hard }

public static class MarkExtensions
{
    public static Mark Opposite(this Mark mark) => mark switch
    {
        Mark.X => Mark.O,
        Mark.O => Mark.X,
        _ => Mark.None
    };
}


