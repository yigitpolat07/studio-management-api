using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üyenin eksik kalan bölgelerine göre önümüzdeki 14 günün oturumlarını sıralar.
public class RecommendationService(IStudioRepository repository, BodyMapService bodyMap, SessionService sessions, StudioClock clock)
{
    public IReadOnlyList<RecommendationDto> GetRecommendations(int memberId)
    {
        var map = bodyMap.GetMemberMap(memberId, 30);
        var regions = map.Current.Regions.ToDictionary(x => x.Id);
        var max = map.Current.Regions.Max(x => x.Points);
        var effects = repository.GetLessonEffects().ToLookup(x => x.LessonTypeId);
        var joined = repository.GetMemberSessionIds(memberId).ToHashSet();
        var result = new List<RecommendationDto>();

        foreach (var session in sessions.GetBetween(clock.Today, clock.Today.AddDays(14)))
        {
            if (joined.Contains(session.Id) || sessions.HasStarted(session)) continue;

            var score = 0;
            var bestPart = 0;
            var reason = "";
            var warnings = new List<string>();
            var tooHard = false;

            foreach (var effect in effects[session.LessonTypeId])
            {
                var region = regions[effect.RegionId];
                if (map.CareRegionIds.Contains(region.Id))
                {
                    // Dikkat bölgesini yoğun çalıştıran ders önerilmez, hafif olan uyarıyla gösterilir.
                    if (effect.Intensity == 3) tooHard = true;
                    warnings.Add(region.Name);
                    continue;
                }

                // Bölge ne kadar az çalıştıysa puan o kadar artar. Hedef bölgenin puanı iki katıdır.
                var missing = max - region.Points + 1;
                var isFocus = map.FocusRegionIds.Contains(region.Id);
                var part = missing * effect.Intensity * (isFocus ? 2 : 1);
                score += part;
                if (part > bestPart)
                {
                    bestPart = part;
                    reason = isFocus
                        ? $"Hedef bölgen {region.Name} için {effect.Intensity}/3 yoğunlukta."
                        : $"{region.Name} son 30 günde {region.Points} puanda; bu ders {effect.Intensity}/3 çalıştırıyor.";
                }
            }

            if (tooHard || score == 0) continue;
            var warning = warnings.Count == 0 ? null : $"Dikkat bölgesi: {string.Join(", ", warnings)}. Eğitmene bildirin.";
            result.Add(new RecommendationDto(session, score, reason, warning));
        }

        return result.OrderByDescending(x => x.Score).ThenBy(x => x.Session.Date).Take(5).ToArray();
    }
}
