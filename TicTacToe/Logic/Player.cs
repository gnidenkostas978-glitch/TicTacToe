using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;

public abstract class Player
{
    protected Player(string name, Mark mark)
    {
        Name = name;
        Mark = mark;
    }

    public string Name { get; }
    public Mark Mark { get; }

    public abstract Position ChooseMove(Board board);
}


