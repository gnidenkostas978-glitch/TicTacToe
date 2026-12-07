using NoughtsCrosses.Logic;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.UI;


public class ConsoleMoveProvider : IMoveProvider
{
    private readonly IUserInterface _ui;

    public ConsoleMoveProvider(IUserInterface ui) => _ui = ui;

    public Position RequestMove(Board board, string playerName, Mark mark)
    {
        while (true)
        {
            string input = _ui.Ask($"{playerName} ({mark}), ваш хід (рядок стовпець): ");

            if (!TryParse(input, out Position position))
            {
                _ui.ShowError("Введіть два числа від 1 до 3, наприклад: 2 3");
                continue;
            }
            if (!board.IsCellFree(position))
            {
                _ui.ShowError("Ця клітинка вже зайнята.");
                continue;
            }
            return position;
        }
    }

    private static bool TryParse(string input, out Position position)
    {
        position = default;
        var parts = input.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

        // Підтримуємо і "2 3", і "23".
        if (parts.Length == 1 && parts[0].Length == 2)
            parts = new[] { parts[0][0].ToString(), parts[0][1].ToString() };

        if (parts.Length != 2 ||
            !int.TryParse(parts[0], out int row) ||
            !int.TryParse(parts[1], out int col))
            return false;

        if (row < 1 || row > Board.Size || col < 1 || col > Board.Size)
            return false;

        position = new Position(row - 1, col - 1);
        return true;
    }
}


