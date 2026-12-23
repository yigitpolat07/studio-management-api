using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Seçilen tarihin haftalık ve aylık raporunu döndürür. Tarih verilmezse bugün kullanılır.
[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService service) : ControllerBase
{
    [HttpGet("getReport")]
    public ActionResult<ReportDto> GetReport([FromQuery] DateOnly? date)
    {
        return Ok(service.GetReport(date));
    }
}
