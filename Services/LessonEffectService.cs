using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türünün hangi bölgeyi ne kadar çalıştırdığını yönetir.
public class LessonEffectService(IStudioRepository repository, BodyMapService bodyMap)
{
    public IReadOnlyList<LessonEffectDto> GetEffects(int lessonTypeId)
    {
        CheckLessonType(lessonTypeId);
        return repository.GetLessonEffects().Where(x => x.LessonTypeId == lessonTypeId)
            .Select(x => new LessonEffectDto(x.RegionId, x.Intensity)).ToArray();
    }

    public IReadOnlyList<LessonEffectDto> UpdateEffects(int lessonTypeId, LessonEffectsRequest request)
    {
        CheckLessonType(lessonTypeId);
        var effects = request.Effects ?? throw new ValidationException("Etki listesi zorunludur.");
        if (effects.Select(x => x.RegionId).Distinct().Count() != effects.Length)
            throw new ValidationException("Aynı bölge birden fazla kez gönderilemez.");
        bodyMap.CheckRegions(effects.Select(x => x.RegionId));
        repository.ReplaceLessonEffects(lessonTypeId,
            effects.Select(x => new LessonEffect(lessonTypeId, x.RegionId, x.Intensity)).ToArray());
        return GetEffects(lessonTypeId);
    }

    private void CheckLessonType(int id)
    {
        if (!repository.GetLessonTypes().Any(x => x.Id == id)) throw new KeyNotFoundException("Ders türü bulunamadı.");
    }
}
