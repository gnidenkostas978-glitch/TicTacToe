using System.Text.Json.Serialization;

namespace NoughtsCrosses.Models;


public class GameRecord
{
    public GameRecord() { }

    public GameRecord(int userId, BotDifficulty difficulty, GameResult result,
                      int ratingChange, int ratingAfter, DateTime playedAt)
    {
        UserId = userId;
        Difficulty = difficulty;
        Result = result;
        RatingChange = ratingChange;
        RatingAfter = ratingAfter;
        PlayedAt = playedAt;
    }

    [JsonInclude] public int UserId { get; private set; }
    [JsonInclude] public BotDifficulty Difficulty { get; private set; }
    [JsonInclude] public GameResult Result { get; private set; }
    [JsonInclude] public int RatingChange { get; private set; }
    [JsonInclude] public int RatingAfter { get; private set; }
    [JsonInclude] public DateTime PlayedAt { get; private set; }
}


