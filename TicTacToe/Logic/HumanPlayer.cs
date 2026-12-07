using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;

public class HumanPlayer : Player
{
    private readonly IMoveProvider _moveProvider;

    public HumanPlayer(string name, Mark mark, IMoveProvider moveProvider) : base(name, mark)
    {
        _moveProvider = moveProvider;
    }

    public override Position ChooseMove(Board board) =>
        _moveProvider.RequestMove(board, Name, Mark);
}


