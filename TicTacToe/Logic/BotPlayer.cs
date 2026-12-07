using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;


public abstract class BotPlayer : Player
{
    protected static readonly Random Rng = new();

    protected BotPlayer(Mark mark) : base("Комп'ютер", mark) { }

    protected Position RandomFreeCell(Board board)
    {
        var free = board.FreeCells();
        return free[Rng.Next(free.Count)];
    }
}


public class RandomBot : BotPlayer
{
    public RandomBot(Mark mark) : base(mark) { }

    public override Position ChooseMove(Board board) => RandomFreeCell(board);
}


public class SmartBot : BotPlayer
{
    private readonly double _mistakeChance;

    public SmartBot(Mark mark, double mistakeChance = 0.15) : base(mark)
    {
        _mistakeChance = mistakeChance;
    }

    public override Position ChooseMove(Board board)
    {
        if (Rng.NextDouble() < _mistakeChance)
            return RandomFreeCell(board);

        int bestScore = int.MinValue;
        var bestMoves = new List<Position>();

        foreach (var move in board.FreeCells())
        {
            var next = board.Clone();
            next.Place(move, Mark);
            int score = Minimax(next, Mark.Opposite(), 1);

            if (score > bestScore)
            {
                bestScore = score;
                bestMoves.Clear();
            }
            if (score == bestScore)
                bestMoves.Add(move);
        }
        return bestMoves[Rng.Next(bestMoves.Count)];
    }

    private int Minimax(Board board, Mark turn, int depth)
    {
        Mark winner = board.GetWinner();
        if (winner == Mark) return 10 - depth;
        if (winner != Mark.None) return depth - 10;
        if (board.IsFull) return 0;

        bool maximizing = turn == Mark;
        int best = maximizing ? int.MinValue : int.MaxValue;

        foreach (var move in board.FreeCells())
        {
            var next = board.Clone();
            next.Place(move, turn);
            int score = Minimax(next, turn.Opposite(), depth + 1);
            best = maximizing ? Math.Max(best, score) : Math.Min(best, score);
        }
        return best;
    }
}


