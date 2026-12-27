using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LiarGame.Api.Controllers;

[ApiController]
[Route("api/words")]
public sealed class WordsController(GameService game) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<WordCatalogEntry> GetWords() => game.GetWords();

    [HttpPost]
    public ActionResult<WordCatalogEntry> AddWord([FromBody] WordRequest request)
    {
        try
        {
            var word = game.AddWord(
                request.Word ?? string.Empty,
                request.Category ?? string.Empty,
                request.Hint ?? string.Empty);
            return CreatedAtAction(
                nameof(GetWords),
                new WordCatalogEntry(word.Word, word.Category));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}

public sealed record WordRequest(
    [param: Required] string? Word,
    [param: Required] string? Category,
    [param: Required] string? Hint);
