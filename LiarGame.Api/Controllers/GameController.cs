using Microsoft.AspNetCore.Mvc;

namespace LiarGame.Api.Controllers;

[ApiController]
[Route("api/game")]
public sealed class GameController(GameService game) : ControllerBase
{
    [HttpGet]
    public GameSnapshot GetGame() => game.GetSnapshot();

    [HttpPost("players")]
    public ActionResult<JoinResult> Join([FromBody] JoinRequest request)
    {
        try
        {
            return Ok(game.Join(request.Name ?? string.Empty, request.DeviceId ?? string.Empty));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("players/heartbeat")]
    public IActionResult Heartbeat([FromBody] PlayerSession request)
    {
        try
        {
            game.Heartbeat(request.Token);
            return NoContent();
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("players/leave")]
    public ActionResult<GameSnapshot> Leave([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.Leave(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("rounds")]
    public ActionResult<GameSnapshot> StartRound([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.StartRound(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("rounds/finish")]
    public ActionResult<GameSnapshot> EndRound([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.EndRound(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("assignment")]
    public ActionResult<PlayerAssignment> GetAssignment([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.GetAssignment(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("player-status")]
    public ActionResult<PlayerGameStatus> GetPlayerStatus([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.GetPlayerStatus(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("vote-request")]
    public ActionResult<GameSnapshot> RequestVote([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.RequestVote(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("word-skip")]
    public ActionResult<GameSnapshot> RequestWordSkip([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.RequestWordSkip(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("votes")]
    public ActionResult<GameSnapshot> CastVote([FromBody] VoteCastRequest request)
    {
        try
        {
            return Ok(game.CastVote(request.Token, request.PlayerName ?? string.Empty));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("votes/undo")]
    public ActionResult<GameSnapshot> UndoVote([FromBody] PlayerSession request)
    {
        try
        {
            return Ok(game.UndoVote(request.Token));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}

public sealed record JoinRequest(string? Name, string? DeviceId);

public sealed record PlayerSession(string Token);

public sealed record VoteCastRequest(string Token, string? PlayerName);
