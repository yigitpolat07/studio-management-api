using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Ders türü listeleme, ekleme, düzenleme ve silme isteklerini karşılar.
[ApiController]
[Route("api/lesson-types")]
public class LessonTypesController(LessonTypeService service) : ControllerBase
{
    [HttpGet("getLessonTypes")]
    public ActionResult<IReadOnlyList<LookupDto>> GetLessonTypes()
    {
        return Ok(service.GetLessonTypes());
    }

    [HttpPost("createLessonType")]
    public ActionResult<LookupDto> Create(NameRequest request)
    {
        var saved = service.Create(request);
        return CreatedAtAction(nameof(GetLessonTypes), saved);
    }

    [HttpPut("updateLessonType/{id:int}")]
    public ActionResult<LookupDto> Update(int id, NameRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteLessonType/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
