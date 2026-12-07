using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;

public record GameOutcome(Player? Winner)
{
    public bool IsDraw => Winner == null;
}


public class TicTacToeGame
{
    private readonly Player _first;
    private readonly Player _second;

    public TicTacToeGame(Player first, Player second)
    {
        _first = first;
        _second = second;
        Board = new Board();
    }

    public Board Board { get; }

   
    public event Action<Board>? BoardChanged;

    public GameOutcome Play()
    {
        Player current = _first;

        while (true)
        {
            Position move = current.ChooseMove(Board);
            Board.Place(move, current.Mark);
            BoardChanged?.Invoke(Board);

            if (Board.GetWinner() != Mark.None)
                return new GameOutcome(current);
            if (Board.IsFull)
                return new GameOutcome(null);

            current = current == _first ? _second : _first;
        }
    }
}


