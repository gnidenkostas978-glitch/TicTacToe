using System.Text.Json;
using NoughtsCrosses.Models;

namespace NoughtsCrosses.Data;

/// <summary>Помилка доступу до сховища даних (читання або запис файлу).</summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception inner) : base(message, inner) { }
}

internal class DatabaseSnapshot
{
    public List<User> Users { get; set; } = new();
    public List<GameRecord> Games { get; set; } = new();
}

public class FakeDatabase
{
    private readonly string _filePath;

    public FakeDatabase(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    public List<User> Users { get; private set; } = new();
    public List<GameRecord> Games { get; private set; } = new();

    /// <summary>Текст попередження, якщо базу не вдалося прочитати (інакше null).</summary>
    public string? LoadWarning { get; private set; }

    public void Save()
{
    try
    {
        var snapshot = new DatabaseSnapshot { Users = Users, Games = Games };
        var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        throw new DataAccessException($"Не вдалося зберегти базу даних: {ex.Message}", ex);
    }
}

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            var snapshot = JsonSerializer.Deserialize<DatabaseSnapshot>(File.ReadAllText(_filePath));
            if (snapshot == null) return;
            Users = snapshot.Users;
            Games = snapshot.Games;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            LoadWarning = $"Не вдалося прочитати базу даних ({ex.Message}). Починаємо з порожньої бази.";
        }
    }
}
