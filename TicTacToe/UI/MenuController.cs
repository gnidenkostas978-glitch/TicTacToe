using NoughtsCrosses.Logic;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.UI;


public class MenuController
{
    private readonly IUserInterface _ui;
    private readonly AuthService _auth;
    private readonly GameService _games;
    private readonly StatisticsService _stats;
    private readonly IMoveProvider _moveProvider;

    public MenuController(IUserInterface ui, AuthService auth, GameService games,
                          StatisticsService stats, IMoveProvider moveProvider)
    {
        _ui = ui;
        _auth = auth;
        _games = games;
        _stats = stats;
        _moveProvider = moveProvider;
    }

    public void Run()
    {
        while (true)
        {
            _ui.Clear();
            _ui.ShowMessage("=== ХРЕСТИКИ-НУЛИКИ ===");
            _ui.ShowMessage("1. Вхід");
            _ui.ShowMessage("2. Реєстрація");
            _ui.ShowMessage("0. Вихід");

            switch (_ui.Ask("Ваш вибір: ").Trim())
            {
                case "1":
                    var loggedIn = Authenticate(_auth.Login, registering: false);
                    if (loggedIn != null) RunUserMenu(loggedIn);
                    break;
                case "2":
                    var registered = Authenticate(_auth.Register, registering: true);
                    if (registered != null) RunUserMenu(registered);
                    break;
                case "0":
                    return;
                default:
                    _ui.ShowError("Невідомий пункт меню.");
                    _ui.WaitForKey();
                    break;
            }
        }
    }

    private User? Authenticate(Func<string, string, User> action, bool registering)
    {
        string username = _ui.Ask("Логін: ");
        string password = _ui.AskSecret("Пароль: ");
        try
        {
            var user = action(username, password);
            _ui.ShowSuccess(registering
                ? $"Акаунт створено. Вітаємо, {user.Username}!"
                : $"Ласкаво просимо, {user.Username}!");
            _ui.WaitForKey();
            return user;
        }
        catch (DomainException ex)
        {
            _ui.ShowError(ex.Message);
            _ui.WaitForKey();
            return null;
        }
    }

    private void RunUserMenu(User user)
    {
        while (true)
        {
            _ui.Clear();
            _ui.ShowMessage($"Гравець: {user.Username} | Рейтинг: {user.Rating}");
            _ui.ShowMessage("1. Грати");
            _ui.ShowMessage("2. Мій рейтинг");
            _ui.ShowMessage("3. Таблиця лідерів");
            _ui.ShowMessage("4. Історія ігор");
            _ui.ShowMessage("0. Вийти з акаунта");

            switch (_ui.Ask("Ваш вибір: ").Trim())
            {
                case "1":
                    Play(user);
                    break;
                case "2":
                    _ui.ShowMessage($"Ваш рейтинг: {user.Rating}");
                    _ui.WaitForKey();
                    break;
                case "3":
                    _ui.ShowLeaderboard(_stats.GetLeaderboard());
                    _ui.WaitForKey();
                    break;
                case "4":
                    _ui.ShowHistory(_stats.GetHistory(user));
                    _ui.WaitForKey();
                    break;
                case "0":
                    return;
                default:
                    _ui.ShowError("Невідомий пункт меню.");
                    _ui.WaitForKey();
                    break;
            }
        }
    }

    private BotDifficulty AskDifficulty()
{
    while (true)
    {
        _ui.ShowMessage("Оберіть складність: 1 - легка, 2 - складна");
        switch (_ui.Ask("Ваш вибір: ").Trim())
        {
            case "1": return BotDifficulty.Easy;
            case "2": return BotDifficulty.Hard;
            default: _ui.ShowError("Введіть 1 або 2."); break;
        }
    }
}


private void Play(User user)
{
    var difficulty = AskDifficulty();
    var humanMark = AskMark();

    var game = _games.CreateGame(user, difficulty, humanMark, _moveProvider);
    game.BoardChanged += _ui.ShowBoard;

    _ui.Clear();
    _ui.ShowMessage(humanMark == Mark.X
        ? "Ви граєте за X і ходите першим."
        : "Ви граєте за O. Комп'ютер ходить першим.");
    _ui.ShowBoard(game.Board);

    var outcome = game.Play();
    var record = _games.CompleteGame(user, difficulty, outcome);

    string summary = $"{ConsoleUserInterface.ResultName(record.Result)}! " +
                     $"Зміна рейтингу: {(record.RatingChange >= 0 ? "+" : "")}{record.RatingChange}. " +
                     $"Новий рейтинг: {record.RatingAfter}";

    if (record.Result == GameResult.Loss) _ui.ShowError(summary);
    else _ui.ShowSuccess(summary);
    _ui.WaitForKey();
}
    private Mark AskMark()
{
    while (true)
    {
        _ui.ShowMessage("Чим граєте?");
        _ui.ShowMessage("1 - хрестики (X, ходите першим)");
        _ui.ShowMessage("2 - нулики (O, комп'ютер ходить першим)");
        _ui.ShowMessage("3 - підкинути монету (випадковий вибір)");
        switch (_ui.Ask("Ваш вибір: ").Trim())
        {
            case "1": return Mark.X;
            case "2": return Mark.O;
            case "3":
                var mark = _games.TossCoin();
                _ui.ShowSuccess(mark == Mark.X
                    ? "Монета: випали хрестики (X). Ви ходите першим."
                    : "Монета: випали нулики (O). Комп'ютер ходить першим.");
                _ui.WaitForKey();
                return mark;
            default:
                _ui.ShowError("Введіть 1, 2 або 3.");
                break;
        }
    }
}
}

