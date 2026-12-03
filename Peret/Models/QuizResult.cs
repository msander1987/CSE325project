using System.ComponentModel.DataAnnotations;

namespace Peret.Models;

// Identifies which trivia game mode was played
public enum GameMode
{
    ChapterQuest = 1,
    ScriptureQuiz = 2
}

// Controls how much chapter context is shown in Chapter Quest
public enum QuestDifficulty
{
    Easy = 1,   // First 6 verses
    Medium = 2, // First 3 verses
    Hard = 3    // Single random verse
}

// Stores completed solo or group trivia session results
public class QuizResult
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    [Required]
    [MaxLength(60)]
    public string PlayerName { get; set; } = string.Empty;

    public GameMode Mode { get; set; }

    public bool IsGroupGame { get; set; }

    public int TotalScore { get; set; }

    public int QuestionsPlayed { get; set; }

    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;
}