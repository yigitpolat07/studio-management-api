using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Bütün üyelerin aidat kayıtlarını listeler; aidat ekler ve hatalı kaydı siler.
[ApiController]
[Route("api/dues")]
public class DuesController(MembershipFeeService service) : ControllerBase
{
    [HttpGet("getDues/{period}")]
    public ActionResult<IReadOnlyList<DueListDto>> GetDues(string period)
    {
        return Ok(service.GetDues(period));
    }

    [HttpPost("createDue")]
    public ActionResult<MembershipDueDto> Create(CreateDueRequest request)
    {
        var due = service.CreateDue(request);
        return CreatedAtAction(nameof(GetDues), new { period = due.Period }, due);
    }

    [HttpDelete("deleteDue/{memberId:int}/{period}")]
    public IActionResult Delete(int memberId, string period)
    {
        service.DeleteDue(memberId, period);
        return NoContent();
    }
}
