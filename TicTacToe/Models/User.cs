using System.Text.Json.Serialization;

namespace NoughtsCrosses.Models;


public class User
{
    public const int StartRating = 1000;

    
    public User() { }

    public User(int id, string username, string passwordHash)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        Rating = StartRating;
    }

    [JsonInclude] public int Id { get; private set; }
    [JsonInclude] public string Username { get; private set; } = "";
    [JsonInclude] public string PasswordHash { get; private set; } = "";
    [JsonInclude] public int Rating { get; private set; }

   
    public void ApplyRatingChange(int delta) => Rating = Math.Max(0, Rating + delta);
    public void SetPasswordHash(string hash) => PasswordHash = hash;
}


