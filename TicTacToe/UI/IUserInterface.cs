using NoughtsCrosses.Logic;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.UI;


public interface IUserInterface
{
    void Clear();
    void ShowMessage(string message);
    void ShowSuccess(string message);
    void ShowError(string message);
    string Ask(string prompt);
    string AskSecret(string prompt);
    void ShowBoard(Board board);
    void ShowHistory(IReadOnlyList<GameRecord> history);
    void ShowLeaderboard(IReadOnlyList<User> users);
    void WaitForKey();
}


