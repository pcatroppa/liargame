using Microsoft.AspNetCore.Mvc;

namespace LiarGame.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(GameRoomManager rooms) : ControllerBase
{
    [HttpPost]
    public ActionResult<RoomSession> Create([FromBody] JoinRequest request)
    {
        try
        {
            return Ok(rooms.CreateRoom(request.Name ?? string.Empty, request.DeviceId ?? string.Empty));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    [HttpPost("{roomCode}/players")]
    public ActionResult<RoomSession> Join(string roomCode, [FromBody] JoinRequest request)
    {
        try
        {
            return Ok(rooms.JoinRoom(
                roomCode,
                request.Name ?? string.Empty,
                request.DeviceId ?? string.Empty));
        }
        catch (GameRuleException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}
