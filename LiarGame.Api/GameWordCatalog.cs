using System.Text.RegularExpressions;

namespace LiarGame.Api;

public sealed class GameWordCatalog
{
    private readonly object _gate = new();
    private readonly List<GameWord> _words = [.. GameService.GetStarterWords()];

    public int Count
    {
        get
        {
            lock (_gate)
            {
                return _words.Count;
            }
        }
    }

    public IReadOnlyList<WordCatalogEntry> GetWords()
    {
        lock (_gate)
        {
            return _words
                .OrderBy(entry => entry.Category, StringComparer.OrdinalIgnoreCase)
                .ThenBy(entry => entry.Word, StringComparer.OrdinalIgnoreCase)
                .Select(entry => new WordCatalogEntry(entry.Word, entry.Category))
                .ToArray();
        }
    }

    internal GameWord[] GetAllWords()
    {
        lock (_gate)
        {
            return [.. _words];
        }
    }

    public GameWord AddWord(string word, string category, string hint)
    {
        var cleanWord = word.Trim();
        if (cleanWord.Length is < 1 or > 40)
        {
            throw new GameRuleException("Word must be between 1 and 40 characters.");
        }

        var cleanCategory = category.Trim();
        if (cleanCategory.Length is < 1 or > 30)
        {
            throw new GameRuleException("Category must be between 1 and 30 characters.");
        }

        var cleanHint = hint.Trim();
        if (cleanHint.Length is < 1 or > 40)
        {
            throw new GameRuleException("Hint must be between 1 and 40 characters.");
        }

        if (HintContainsWord(cleanWord, cleanHint))
        {
            throw new GameRuleException("Hint cannot contain the word.");
        }

        lock (_gate)
        {
            if (_words.Any(entry => string.Equals(entry.Word, cleanWord, StringComparison.OrdinalIgnoreCase)))
            {
                throw new GameRuleException("That word is already in the list.");
            }

            var entry = new GameWord(cleanWord, cleanCategory, cleanHint, cleanHint, cleanHint);
            _words.Add(entry);
            return entry;
        }
    }

    private static bool HintContainsWord(string word, string hint)
    {
        var normalizedWord = Regex.Replace(word, @"[^\p{L}\p{N}]+", " ").Trim();
        var normalizedHint = Regex.Replace(hint, @"[^\p{L}\p{N}]+", " ").Trim();
        return hint.Contains(word, StringComparison.OrdinalIgnoreCase) ||
            normalizedHint.Contains(normalizedWord, StringComparison.OrdinalIgnoreCase);
    }
}
