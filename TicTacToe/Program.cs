using System.Text;
using NoughtsCrosses.Data;
using NoughtsCrosses.Logic;
using NoughtsCrosses.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

IUserInterface ui = new ConsoleUserInterface();

// Composition root: тут збираються всі залежності.
var database = new FakeDatabase(Path.Combine(AppContext.BaseDirectory, "database.json"));
if (database.LoadWarning != null)
{
    ui.ShowError(database.LoadWarning);
    ui.WaitForKey();
}

IUserRepository users = new UserRepository(database);
IGameHistoryRepository history = new GameHistoryRepository(database);

var auth = new AuthService(users, new Pbkdf2PasswordHasher());
var games = new GameService(users, history, new SimpleRatingStrategy());
var stats = new StatisticsService(users, history);

var menu = new MenuController(ui, auth, games, stats, new ConsoleMoveProvider(ui));

try
{
    menu.Run();
}
catch (DataAccessException ex)
{
    ui.ShowError(ex.Message);
    ui.ShowError("Програму буде закрито.");
}
