using NoughtsCrosses.Data;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.Logic;

/// <summary>Реєстрація та вхід користувача.</summary>
public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;

    public AuthService(IUserRepository users, IPasswordHasher hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    public User Register(string username, string password)
    {
        username = username.Trim();
        if (username.Length < 3)
            throw new DomainException("Логін має містити щонайменше 3 символи.");
        if (password.Length < 4)
            throw new DomainException("Пароль має містити щонайменше 4 символи.");
        if (_users.GetByUsername(username) != null)
            throw new DomainException("Користувач з таким логіном уже існує.");

        return _users.Add(username, _hasher.Hash(password));
    }

    public User Login(string username, string password)
{
    var user = _users.GetByUsername(username.Trim());
    if (user == null || !_hasher.Verify(password, user.PasswordHash))
        throw new DomainException("Невірний логін або пароль.");

    if (_hasher.NeedsRehash(user.PasswordHash))
    {
        user.SetPasswordHash(_hasher.Hash(password));
        _users.Update(user);
    }
    return user;
 }
}


