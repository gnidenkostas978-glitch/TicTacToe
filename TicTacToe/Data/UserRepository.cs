using NoughtsCrosses.Models;

namespace NoughtsCrosses.Data;

public class UserRepository : IUserRepository
{
    private readonly FakeDatabase _db;

    public UserRepository(FakeDatabase db) => _db = db;

    public User? GetByUsername(string username) =>
        _db.Users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

    public User Add(string username, string passwordHash)
    {
        int id = _db.Users.Count == 0 ? 1 : _db.Users.Max(u => u.Id) + 1;
        var user = new User(id, username, passwordHash);
        _db.Users.Add(user);
        _db.Save();
        return user;
    }

    public void Update(User user) => _db.Save();

    public IReadOnlyList<User> GetTop(int count) =>
        _db.Users.OrderByDescending(u => u.Rating)
                 .ThenBy(u => u.Username)
                 .Take(count)
                 .ToList();
}


