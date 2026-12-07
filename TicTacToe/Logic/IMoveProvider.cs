using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;


public interface IMoveProvider
{
    Position RequestMove(Board board, string playerName, Mark mark);
}


