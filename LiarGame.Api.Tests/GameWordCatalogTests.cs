using Xunit;

namespace LiarGame.Api.Tests;

public sealed class GameWordCatalogTests
{
    [Fact]
    public void GetWords_ReturnsPublicEntriesWithoutHints()
    {
        var catalog = new GameWordCatalog();

        var words = catalog.GetWords();

        Assert.NotEmpty(words);
        Assert.All(words, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.Word));
            Assert.False(string.IsNullOrWhiteSpace(entry.Category));
        });
    }

    [Fact]
    public void AddWord_AddsWordAndRejectsDuplicateCaseInsensitively()
    {
        var catalog = new GameWordCatalog();

        catalog.AddWord("Test Word", "Testing", "mechanism");

        Assert.Contains(catalog.GetWords(), entry =>
            entry.Word == "Test Word" && entry.Category == "Testing");
        Assert.Throws<GameRuleException>(() =>
            catalog.AddWord("test word", "Testing", "another hint"));
    }

    [Fact]
    public void AddWord_RejectsHintContainingWord()
    {
        var catalog = new GameWordCatalog();

        Assert.Throws<GameRuleException>(() =>
            catalog.AddWord("Pineapple", "Food", "spiky pineapple"));
    }
}
