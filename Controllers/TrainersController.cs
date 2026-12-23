using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Eğitmen listeleme, ekleme, düzenleme, silme ve saatlik ücret isteklerini karşılar.
[ApiController]
[Route("api/trainers")]
public class TrainersController(TrainerService service) : ControllerBase
{
    [HttpGet("getTrainers")]
    public ActionResult<IReadOnlyList<LookupDto>> GetTrainers()
    {
        return Ok(service.GetTrainers());
    }

    [HttpGet("getTrainerFee/{id:int}")]
    public ActionResult<TrainerFeeDto> GetFee(int id)
    {
        return Ok(service.GetTrainerFee(id));
    }

    [HttpPut("updateTrainerFee/{id:int}")]
    public ActionResult<TrainerFeeDto> UpdateFee(int id, TrainerFeeRequest request)
    {
        return Ok(service.UpdateTrainerFee(id, request));
    }

    [HttpPost("createTrainer")]
    public ActionResult<LookupDto> Create(NameRequest request)
    {
        var saved = service.Create(request);
        return CreatedAtAction(nameof(GetTrainers), saved);
    }

    [HttpPut("updateTrainer/{id:int}")]
    public ActionResult<LookupDto> Update(int id, NameRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteTrainer/{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}
