using Microsoft.EntityFrameworkCore;
using Peret.Data;
using Peret.Models;

namespace Peret.Services;

// Represents a single round prompt for the Chapter Quest proximity game
public class ChapterQuestPrompt
{
    public int RoundNumber { get; set; }
    public int TargetGlobalIndex { get; set; }
    public string TargetBook { get; set; } = string.Empty;
    public int TargetChapter { get; set; }
    public string DisplayText { get; set; } = string.Empty;
}

// Handles trivia round generation
public class TriviaService
{
    private readonly ApplicationDbContext _db;
    private readonly ScriptureService _scriptureService;
    private readonly Random _random = new();

    public TriviaService(ApplicationDbContext db, ScriptureService scriptureService)
    {
        _db = db;
        _scriptureService = scriptureService;
    }

    // Generates unique random chapter prompts across the global 1-239 chapter index
    public List<ChapterQuestPrompt> GenerateChapterQuestRounds(int roundCount, QuestDifficulty difficulty)
    {
        int totalChapters = _scriptureService.TotalGlobalChapters;
        if (totalChapters == 0) return new();

        int actualRounds = Math.Min(roundCount, totalChapters);
        var selectedIndices = Enumerable.Range(1, totalChapters)
            .OrderBy(_ => _random.Next())
            .Take(actualRounds)
            .ToList();

        var prompts = new List<ChapterQuestPrompt>();
        for (int i = 0; i < selectedIndices.Count; i++)
        {
            var info = _scriptureService.GetChapterByGlobalIndex(selectedIndices[i]);
            if (info == null) continue;

            prompts.Add(new ChapterQuestPrompt
            {
                RoundNumber = i + 1,
                TargetGlobalIndex = info.GlobalIndex,
                TargetBook = info.BookName,
                TargetChapter = info.ChapterNumber,
                DisplayText = FormatChapterClue(info, difficulty)
            });
        }

        return prompts;
    }

    // Formats scripture text according to the selected difficulty level
    private string FormatChapterClue(GlobalChapterInfo info, QuestDifficulty difficulty)
    {
        if (info.Verses.Count == 0) return string.Empty;

        return difficulty switch
        {
            // Easy: first 6 verses for broader chapter context
            QuestDifficulty.Easy => string.Join("\n\n",
                info.Verses.Take(6).Select((verseText, idx) => $"{idx + 1}. {verseText}")),

            // Medium: first 3 verses of the chapter
            QuestDifficulty.Medium => string.Join("\n\n",
                info.Verses.Take(3).Select((verseText, idx) => $"{idx + 1}. {verseText}")),

            // Hard: single random verse from the chapter
            QuestDifficulty.Hard => FormatSingleRandomVerse(info.Verses),

            _ => string.Empty
        };
    }

    // Picks one random verse from the chapter while keeping its original verse number
    private string FormatSingleRandomVerse(List<string> verses)
    {
        int verseIndex = _random.Next(verses.Count);
        return $"{verseIndex + 1}. {verses[verseIndex]}";
    }

    // Calculates solo Chapter Quest score using chapter distance:
    public int CalculateSoloChapterQuestPoints(int targetGlobalIndex, string guessedBook, int guessedChapter)
    {
        int guessedIndex = _scriptureService.GetGlobalIndex(guessedBook, guessedChapter);
        if (guessedIndex < 0) return 0;

        int distance = Math.Abs(targetGlobalIndex - guessedIndex);
        return distance switch
        {
            0 => 10,
            1 => 5,
            2 => 4,
            3 => 3,
            4 => 2,
            5 => 1,
            _ => 0
        };
    }

    // Retrieves custom study quiz questions using two-step filtering: campaign scope and timeframe or book filter
    public async Task<List<QuizQuestion>> GetScriptureQuizQuestionsAsync(
        string userId,
        bool onlyCurrentCampaign,
        int? currentCampaignNumber,
        string timeframeFilter,
        int currentGlobalProgressIndex = 239,
        string? bookName = null,
        int maxQuestions = 10)
    {
        var query = _db.QuizQuestions.Where(q => q.CreatedByUserId == userId);

        // Apply campaign scope
        if (onlyCurrentCampaign && currentCampaignNumber.HasValue)
        {
            query = query.Where(q => q.CampaignNumber == currentCampaignNumber.Value);
        }

        // Apply timeframe or book filter
        switch (timeframeFilter)
        {
            case "week":
                var weekAgo = DateTime.UtcNow.AddDays(-7);
                query = query.Where(q => q.CreatedAt >= weekAgo);
                break;

            case "month":
                var monthAgo = DateTime.UtcNow.AddDays(-30);
                query = query.Where(q => q.CreatedAt >= monthAgo);
                break;

            case "book" when !string.IsNullOrWhiteSpace(bookName):
                query = query.Where(q => q.Book == bookName);
                break;
        }

        var questions = await query.ToListAsync();

        // Filter from start of scripture (1) up to the current reading position
        if (timeframeFilter == "progress")
        {
            questions = questions
                .Where(q =>
                {
                    int qIndex = _scriptureService.GetGlobalIndex(q.Book, q.Chapter);
                    return qIndex > 0 && qIndex <= currentGlobalProgressIndex;
                })
                .ToList();
        }

        return questions.OrderBy(_ => _random.Next()).Take(maxQuestions).ToList();
    }

    // Persists a completed solo or group trivia session result
    public async Task SaveQuizResultAsync(QuizResult result)
    {
        _db.QuizResults.Add(result);
        await _db.SaveChangesAsync();
    }

    // Returns recent quiz results for a given user
    public async Task<List<QuizResult>> GetRecentResultsAsync(string userId, int take = 10)
    {
        return await _db.QuizResults
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.PlayedAt)
            .Take(take)
            .ToListAsync();
    }
}