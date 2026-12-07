using System.Text;
using NoughtsCrosses.Logic;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.UI;

public class ConsoleUserInterface : IUserInterface
{
    public void Clear()
    {
        try { Console.Clear(); } catch (IOException) { }
    }

    public void ShowMessage(string message) => Console.WriteLine(message);

    public void ShowSuccess(string message) => WriteColored(message, ConsoleColor.Green);

    public void ShowError(string message) => WriteColored(message, ConsoleColor.Red);

    public string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    public string AskSecret(string prompt)
    {
        Console.Write(prompt);
        var sb = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace)
            {
                if (sb.Length > 0)
                {
                    sb.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                sb.Append(key.KeyChar);
                Console.Write('*');
            }
        }
        Console.WriteLine();
        return sb.ToString();
    }

    public void ShowBoard(Board board)
    {
        Console.WriteLine();
        Console.WriteLine("     1   2   3");
        for (int r = 0; r < Board.Size; r++)
        {
            var cells = Enumerable.Range(0, Board.Size).Select(c => Symbol(board[r, c]));
            Console.WriteLine($"  {r + 1}  {string.Join(" | ", cells)}");
            if (r < Board.Size - 1)
                Console.WriteLine("    ---+---+---");
        }
        Console.WriteLine();
    }

    public void ShowHistory(IReadOnlyList<GameRecord> history)
    {
        if (history.Count == 0)
        {
            Console.WriteLine("Ви ще не зіграли жодної гри.");
            return;
        }

        Console.WriteLine($"{"Дата",-18}{"Суперник",-16}{"Результат",-12}{"Зміна",-8}Рейтинг");
        foreach (var g in history)
        {
            string change = g.RatingChange >= 0 ? $"+{g.RatingChange}" : g.RatingChange.ToString();
            Console.WriteLine(
                $"{g.PlayedAt:dd.MM.yyyy HH:mm}  " +
                $"{DifficultyName(g.Difficulty),-16}{ResultName(g.Result),-12}{change,-8}{g.RatingAfter}");
        }
    }

    public void ShowLeaderboard(IReadOnlyList<User> users)
    {
        Console.WriteLine($"{"#",-4}{"Гравець",-20}Рейтинг");
        for (int i = 0; i < users.Count; i++)
            Console.WriteLine($"{i + 1,-4}{users[i].Username,-20}{users[i].Rating}");
    }

    public void WaitForKey()
    {
        Console.WriteLine();
        Console.Write("Натисніть Enter, щоб продовжити...");
        Console.ReadLine();
    }

    public static string DifficultyName(BotDifficulty d) =>
        d == BotDifficulty.Hard ? "Бот (складний)" : "Бот (легкий)";

    public static string ResultName(GameResult r) => r switch
    {
        GameResult.Win => "Перемога",
        GameResult.Loss => "Поразка",
        _ => "Нічия"
    };

    private static string Symbol(Mark mark) => mark switch
    {
        Mark.X => "X",
        Mark.O => "O",
        _ => " "
    };

    private static void WriteColored(string text, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}


