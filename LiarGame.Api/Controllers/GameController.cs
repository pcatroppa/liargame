using Microsoft.AspNetCore.Mvc;

namespace LiarGame.Api.Controllers;

[ApiController]
[Route("api/rooms/{roomCode}/game")]
public sealed class GameController(GameRoomManager rooms) : ControllerBase
{
    [HttpGet]
    public ActionResult<GameSnapshot> GetGame(string roomCode) =>
        Execute(roomCode, game => game.GetSnapshot());

    [HttpPost("players/heartbeat")]
    public IActionResult Heartbeat(string roomCode, [FromBody] PlayerSession request)
    {
        try
        {
            rooms.GetRoom(roomCode).Heartbeat(request.Token);
            return NoContent();
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("players/leave")]
    public ActionResult<GameSnapshot> Leave(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.Leave(request.Token));

    [HttpPost("rounds")]
    public ActionResult<GameSnapshot> StartRound(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.StartRound(request.Token));

    [HttpPost("assignment")]
    public ActionResult<PlayerAssignment> GetAssignment(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.GetAssignment(request.Token));

    [HttpPost("turns")]
    public ActionResult<GameSnapshot> SubmitClue(string roomCode, [FromBody] ClueSubmissionRequest request) =>
        Execute(roomCode, game => game.SubmitClue(request.Token, request.Clue ?? string.Empty));

    [HttpPost("player-status")]
    public ActionResult<PlayerGameStatus> GetPlayerStatus(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.GetPlayerStatus(request.Token));

    [HttpPost("vote-request")]
    public ActionResult<GameSnapshot> RequestVote(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.RequestVote(request.Token));

    [HttpPost("word-skip")]
    public ActionResult<GameSnapshot> RequestWordSkip(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.RequestWordSkip(request.Token));

    [HttpPost("votes")]
    public ActionResult<GameSnapshot> CastVote(string roomCode, [FromBody] VoteCastRequest request) =>
        Execute(roomCode, game => game.CastVote(request.Token, request.PlayerName ?? string.Empty));

    [HttpPost("votes/undo")]
    public ActionResult<GameSnapshot> UndoVote(string roomCode, [FromBody] PlayerSession request) =>
        Execute(roomCode, game => game.UndoVote(request.Token));

    private ActionResult<T> Execute<T>(string roomCode, Func<GameService, T> operation)
    {
        try
        {
            return operation(rooms.GetRoom(roomCode));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}

public sealed record JoinRequest(string? Name, string? DeviceId);

public sealed record PlayerSession(string Token);

public sealed record ClueSubmissionRequest(string Token, string? Clue);

public sealed record VoteCastRequest(string Token, string? PlayerName);
