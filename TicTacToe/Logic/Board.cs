using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;


public class Board
{
    public const int Size = 3;

    private static readonly Position[][] WinningLines = BuildWinningLines();

    private readonly Mark[,] _cells = new Mark[Size, Size];

    public Mark this[int row, int col] => _cells[row, col];

    public bool IsFull => FreeCells().Count == 0;

    public bool IsCellFree(Position p) =>
        p.Row >= 0 && p.Row < Size && p.Col >= 0 && p.Col < Size &&
        _cells[p.Row, p.Col] == Mark.None;

   public void Place(Position p, Mark mark)
{
    if (mark == Mark.None)
        throw new ArgumentException("Некоректний символ гравця.", nameof(mark));

    if (!IsCellFree(p))
        throw new InvalidOperationException("Клітинка зайнята або не існує.");

    _cells[p.Row, p.Col] = mark;
}

    public List<Position> FreeCells()
    {
        var result = new List<Position>();
        for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
                if (_cells[r, c] == Mark.None)
                    result.Add(new Position(r, c));
        return result;
    }

    /// <summary>Повертає X або O, якщо є переможець, інакше Mark.None.</summary>
    public Mark GetWinner()
    {
        foreach (var line in WinningLines)
        {
            Mark first = _cells[line[0].Row, line[0].Col];
            if (first == Mark.None) continue;
            if (line.All(p => _cells[p.Row, p.Col] == first))
                return first;
        }
        return Mark.None;
    }

    public Board Clone()
    {
        var copy = new Board();
        Array.Copy(_cells, copy._cells, _cells.Length);
        return copy;
    }

    private static Position[][] BuildWinningLines()
    {
        var lines = new List<Position[]>();
        for (int i = 0; i < Size; i++)
        {
            lines.Add(Enumerable.Range(0, Size).Select(j => new Position(i, j)).ToArray()); // рядок
            lines.Add(Enumerable.Range(0, Size).Select(j => new Position(j, i)).ToArray()); // стовпець
        }
        lines.Add(Enumerable.Range(0, Size).Select(i => new Position(i, i)).ToArray());
        lines.Add(Enumerable.Range(0, Size).Select(i => new Position(i, Size - 1 - i)).ToArray());
        return lines.ToArray();
    }
}


