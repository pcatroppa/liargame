using Microsoft.AspNetCore.Mvc;

namespace LiarGame.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(GameRoomManager rooms) : ControllerBase
{
    [HttpPost("{roomCode}/players")]
    public ActionResult<RoomSession> JoinOrCreate(string roomCode, [FromBody] JoinRequest request)
    {
        try
        {
            return Ok(rooms.JoinOrCreateRoom(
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
