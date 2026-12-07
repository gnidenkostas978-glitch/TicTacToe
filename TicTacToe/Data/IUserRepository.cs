using NoughtsCrosses.Models;

namespace NoughtsCrosses.Data;

public interface IUserRepository
{
    User? GetByUsername(string username);
    User Add(string username, string passwordHash);
    void Update(User user);
    IReadOnlyList<User> GetTop(int count);
}


