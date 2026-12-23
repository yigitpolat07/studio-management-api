using System.ComponentModel.DataAnnotations;

namespace StudioManagement.DTOs;

public record BodyRegionDto(int Id, string Code, string Name);

// Level figürdeki renktir: 0 hiç, 1 az, 2 orta, 3 çok.
public record RegionScoreDto(int Id, string Code, string Name, int Points, int Level);

public record BodyMapDto(
    DateOnly Start,
    DateOnly End,
    int Balance,
    IReadOnlyList<RegionScoreDto> Regions);

public record MemberMapDto(
    int MemberId,
    string MemberName,
    BodyMapDto Current,
    int PreviousBalance,
    int AttendedCount,
    IReadOnlyList<int> FocusRegionIds,
    IReadOnlyList<int> CareRegionIds,
    IReadOnlyList<SessionDto> History);

public record MemberBalanceDto(int MemberId, string MemberName, int Balance, string WeakestRegion);

public record RecommendationDto(SessionDto Session, int Score, string Reason, string? Warning);

public record LessonEffectDto(int RegionId, int Intensity);

public class LessonEffectRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir bölge seçin.")]
    public int RegionId { get; set; }
    [Range(1, 3, ErrorMessage = "Yoğunluk 1-3 arasında olmalıdır.")]
    public int Intensity { get; set; }
}

public class LessonEffectsRequest
{
    [Required(ErrorMessage = "Etki listesi zorunludur; temizlemek için boş dizi gönderin.")]
    public LessonEffectRequest[]? Effects { get; set; }
}

public class MemberRegionsRequest
{
    [Required(ErrorMessage = "Hedef bölgeler zorunludur; boş dizi olabilir.")]
    public int[]? FocusRegionIds { get; set; }
    [Required(ErrorMessage = "Dikkat bölgeleri zorunludur; boş dizi olabilir.")]
    public int[]? CareRegionIds { get; set; }
}

public class AttendanceRequest
{
    [Required(ErrorMessage = "Yoklama bilgisi (attended) zorunludur.")]
    public bool? Attended { get; set; }
}
