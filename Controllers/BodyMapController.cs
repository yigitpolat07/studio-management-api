using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Vücut Haritası isteklerini ilgili servislere iletir.
[ApiController]
[Route("api/body-map")]
public class BodyMapController(
    BodyMapService bodyMap,
    LessonEffectService effects,
    RecommendationService recommendations) : ControllerBase
{
    [HttpGet("getRegions")]
    public ActionResult<IReadOnlyList<BodyRegionDto>> GetRegions()
    {
        return Ok(bodyMap.GetRegions());
    }

    [HttpGet("getMemberMap/{memberId:int}")]
    public ActionResult<MemberMapDto> GetMemberMap(int memberId, [FromQuery] int days = 30)
    {
        return Ok(bodyMap.GetMemberMap(memberId, days));
    }

    [HttpPut("updateMemberRegions/{memberId:int}")]
    public ActionResult<MemberMapDto> UpdateMemberRegions(int memberId, MemberRegionsRequest request)
    {
        return Ok(bodyMap.UpdateMemberRegions(memberId, request));
    }

    [HttpGet("getRecommendations/{memberId:int}")]
    public ActionResult<IReadOnlyList<RecommendationDto>> GetRecommendations(int memberId)
    {
        return Ok(recommendations.GetRecommendations(memberId));
    }

    [HttpGet("getMemberBalances")]
    public ActionResult<IReadOnlyList<MemberBalanceDto>> GetBalances([FromQuery] int days = 30)
    {
        return Ok(bodyMap.GetBalances(days));
    }

    [HttpGet("getProgramMap")]
    public ActionResult<BodyMapDto> GetProgramMap([FromQuery] DateOnly? date)
    {
        return Ok(bodyMap.GetProgramMap(date));
    }

    [HttpGet("getLessonEffects/{lessonTypeId:int}")]
    public ActionResult<IReadOnlyList<LessonEffectDto>> GetLessonEffects(int lessonTypeId)
    {
        return Ok(effects.GetEffects(lessonTypeId));
    }

    [HttpPut("updateLessonEffects/{lessonTypeId:int}")]
    public ActionResult<IReadOnlyList<LessonEffectDto>> UpdateLessonEffects(int lessonTypeId, LessonEffectsRequest request)
    {
        return Ok(effects.UpdateEffects(lessonTypeId, request));
    }
}
