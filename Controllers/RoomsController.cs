using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Salon listeleme, ekleme, düzenleme ve silme isteklerini karşılar.
[ApiController]
[Route("api/rooms")]
public class RoomsController(RoomService service) : ControllerBase
{
    [HttpGet("getRooms")]
    public ActionResult<IReadOnlyList<LookupDto>> GetRooms()
    {
        return Ok(service.GetRooms());
    }

    [HttpPost("createRoom")]
    public ActionResult<LookupDto> Create(NameRequest request)
    {
        var saved = service.Create(request);
        return CreatedAtAction(nameof(GetRooms), saved);
    }

    [HttpPut("updateRoom/{id:int}")]
    public ActionResult<LookupDto> Update(int id, NameRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteRoom/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
