using Microsoft.AspNetCore.Mvc;

namespace LiarGame.Api.Controllers;

[ApiController]
[Route("api/words")]
public sealed class WordsController(GameService game) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<string> GetWords() => game.GetWords();

    [HttpPost]
    public ActionResult<WordRequest> AddWord([FromBody] WordRequest request)
    {
        try
        {
            var word = game.AddWord(request.Word ?? string.Empty);
            return CreatedAtAction(nameof(GetWords), new { word }, new WordRequest(word));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}

public sealed record WordRequest(string? Word);
