using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Programı listeler; oturum ve oturum katılımcısı isteklerini servise iletir.
[ApiController]
[Route("api/sessions")]
public class SessionsController(SessionService service, SessionMemberService sessionMembers) : ControllerBase
{
    [HttpGet("getTodaySessions")]
    public ActionResult<IReadOnlyList<TodaySessionDto>> GetToday()
    {
        return Ok(service.GetToday());
    }

    [HttpGet("getSessions")]
    public ActionResult<IReadOnlyList<SessionDto>> GetSessions([FromQuery] DateOnly? date, [FromQuery] int? roomId)
        => Ok(service.GetSessions(date, roomId));

    [HttpGet("getSessionById/{id:int}")]
    public ActionResult<SessionDto> GetById(int id)
    {
        return Ok(service.GetById(id));
    }

    [HttpPost("createSession")]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Create(request);
        // 201 yanıtının Location başlığı, yeni oturumun okunabileceği adresi gösterir.
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }

    [HttpPut("updateSession/{id:int}")]
    public ActionResult<SessionDto> Update(int id, SessionRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteSession/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }

    [HttpGet("getWeeklySessions")]
    public ActionResult<WeeklySessionsDto> GetWeekly([FromQuery] DateOnly? date)
    {
        return Ok(service.GetWeekly(date));
    }

    [HttpGet("getSessionMembers/{id:int}")]
    public ActionResult<IReadOnlyList<SessionMemberDto>> GetSessionMembers(int id)
    {
        return Ok(sessionMembers.GetMembers(id));
    }

    [HttpPost("addSessionMember/{id:int}")]
    public ActionResult<IReadOnlyList<SessionMemberDto>> AddSessionMember(int id, SessionMemberRequest request)
    {
        var list = sessionMembers.Add(id, request);
        return CreatedAtAction(nameof(GetSessionMembers), new { id }, list);
    }

    [HttpDelete("deleteSessionMember/{id:int}/{memberId:int}")]
    public IActionResult DeleteSessionMember(int id, int memberId)
    {
        sessionMembers.Delete(id, memberId);
        return NoContent();
    }

    [HttpPut("updateAttendance/{id:int}/{memberId:int}")]
    public ActionResult<IReadOnlyList<SessionMemberDto>> UpdateAttendance(int id, int memberId, AttendanceRequest request)
    {
        return Ok(sessionMembers.UpdateAttendance(id, memberId, request));
    }
}
