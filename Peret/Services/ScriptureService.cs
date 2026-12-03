using System.Text.Json;
using Peret.Models;

namespace Peret.Services
{
    // Represents a chapter mapped to its sequential position across the entire book set
    public class GlobalChapterInfo
    {
        public int GlobalIndex { get; set; }
        public string BookName { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public List<string> Verses { get; set; } = new();
    }

    public class ScriptureService
    {
        private readonly ScriptureRoot _scriptures;
        private readonly List<GlobalChapterInfo> _globalChapters = new();
        private readonly Dictionary<string, int> _chapterIndexLookup = new(StringComparer.OrdinalIgnoreCase);

        public ScriptureService(IWebHostEnvironment env)
        {
            var filePath = Path.Combine(env.WebRootPath, "data", "book-of-mormon.json");

            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                _scriptures = JsonSerializer.Deserialize<ScriptureRoot>(json) ?? new ScriptureRoot();
            }
            else
            {
                _scriptures = new ScriptureRoot();
            }

            // Build the 1-based global chapter index after loading scripture data
            BuildGlobalIndex();
        }

        // Builds a sequential 1-based index across all loaded books and chapters
        // Builds a sequential 1-based index across all loaded books and chapters
        private void BuildGlobalIndex()
        {
            _globalChapters.Clear();
            _chapterIndexLookup.Clear();

            int currentIndex = 1;
            foreach (var book in _scriptures.Books)
            {
                foreach (var chapter in book.Chapters)
                {
                    var chapterInfo = new GlobalChapterInfo
                    {
                        GlobalIndex = currentIndex,
                        BookName = book.Book,
                        ChapterNumber = chapter.Chapter,
                        // Map VerseData objects to plain text strings for GlobalChapterInfo
                        Verses = chapter.Verses.Select(v => v.Text).ToList()
                    };

                    _globalChapters.Add(chapterInfo);
                    _chapterIndexLookup[$"{book.Book}|{chapter.Chapter}"] = currentIndex;
                    currentIndex++;
                }
            }
        }

        public int TotalGlobalChapters => _globalChapters.Count;

        // Returns the chapter matching a 1-based global index, or null if out of range
        public GlobalChapterInfo? GetChapterByGlobalIndex(int globalIndex)
        {
            if (globalIndex < 1 || globalIndex > _globalChapters.Count)
                return null;

            return _globalChapters[globalIndex - 1];
        }

        // Returns the 1-based global index for a book and chapter pair, or -1 if not found
        public int GetGlobalIndex(string bookName, int chapterNumber)
        {
            return _chapterIndexLookup.TryGetValue($"{bookName}|{chapterNumber}", out int index)
                ? index
                : -1;
        }

        // returns de names of the books
        public List<string> GetBookNames()
        {
            return _scriptures.Books.Select(b => b.Book).ToList();
        }

        // returns the number of chapters for each book
        public List<int> GetChapterNumbers(string bookName)
        {
            var book = _scriptures.Books.FirstOrDefault(b => b.Book == bookName);
            return book?.Chapters.Select(c => c.Chapter).ToList() ?? new List<int>();
        }

        // return a complet chapter with verses
        public ChapterData? GetChapter(string bookName, int chapterNumber)
        {
            var book = _scriptures.Books.FirstOrDefault(b => b.Book == bookName);
            return book?.Chapters.FirstOrDefault(c => c.Chapter == chapterNumber);
        }

        // returns a random chapter
        public (string BookName, ChapterData Chapter)? GetRandomChapter()
        {
            if (_scriptures.Books.Count == 0) return null;

            var random = new Random();
            var randomBook = _scriptures.Books[random.Next(_scriptures.Books.Count)];
            if (randomBook.Chapters.Count == 0) return null;

            var randomChapter = randomBook.Chapters[random.Next(randomBook.Chapters.Count)];
            return (randomBook.Book, randomChapter);
        }
    }
}