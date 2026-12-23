using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üyenin geldiği derslerden kas haritasını ve denge puanını hesaplar.
public class BodyMapService(IStudioRepository repository, MemberService members, SessionService sessions, StudioClock clock)
{
    public IReadOnlyList<BodyRegionDto> GetRegions() =>
        repository.GetBodyRegions().Select(x => new BodyRegionDto(x.Id, x.Code, x.Name)).ToArray();

    public MemberMapDto GetMemberMap(int memberId, int days)
    {
        var member = members.GetRequiredMember(memberId);
        CheckDays(days);
        var end = clock.Today;
        var start = end.AddDays(-days + 1);
        var current = BuildMap(start, end, repository.GetMemberPoints(start, end, memberId));

        // Aynı uzunluktaki önceki dönemle karşılaştırma yapılır.
        var previousStart = start.AddDays(-days);
        var previousEnd = start.AddDays(-1);
        var previous = BuildMap(previousStart, previousEnd, repository.GetMemberPoints(previousStart, previousEnd, memberId));

        var choices = repository.GetMemberRegions(memberId);
        var history = sessions.GetAttended(memberId, start, end);
        return new MemberMapDto(memberId, member.Name, current, previous.Balance, history.Count,
            choices.Where(x => x.Kind == "focus").Select(x => x.RegionId).ToArray(),
            choices.Where(x => x.Kind == "care").Select(x => x.RegionId).ToArray(),
            history);
    }

    // Haftanın programı hangi bölgeleri çalıştırıyor? Üyelerden bağımsızdır.
    public BodyMapDto GetProgramMap(DateOnly? date)
    {
        var week = DateRules.Week(date ?? clock.Today);
        return BuildMap(week.Start, week.End, repository.GetProgramPoints(week.Start, week.End));
    }

    // Dengesi en düşük üye en üstte listelenir. Hiç derse gelmeyen üyenin puanı 0'dır.
    public IReadOnlyList<MemberBalanceDto> GetBalances(int days)
    {
        CheckDays(days);
        var end = clock.Today;
        var start = end.AddDays(-days + 1);
        var points = repository.GetMemberPoints(start, end).ToLookup(x => x.MemberId);
        return members.GetMembers().Select(member =>
        {
            var map = BuildMap(start, end, points[member.Id].ToArray());
            var weakest = map.Balance == 0 ? "Henüz derse gelmedi" : map.Regions.OrderBy(x => x.Points).First().Name;
            return new MemberBalanceDto(member.Id, member.Name, map.Balance, weakest);
        }).OrderBy(x => x.Balance).ToArray();
    }

    public MemberMapDto UpdateMemberRegions(int memberId, MemberRegionsRequest request)
    {
        members.GetRequiredMember(memberId);
        var focus = request.FocusRegionIds ?? [];
        var care = request.CareRegionIds ?? [];
        var all = focus.Concat(care).ToArray();
        if (all.Distinct().Count() != all.Length)
            throw new ValidationException("Bir bölge yalnızca bir kez, hedef veya dikkat olarak seçilebilir.");
        CheckRegions(all);
        repository.ReplaceMemberRegions(memberId,
            focus.Select(x => new MemberRegion(memberId, x, "focus"))
                .Concat(care.Select(x => new MemberRegion(memberId, x, "care"))).ToArray());
        return GetMemberMap(memberId, 30);
    }

    internal void CheckRegions(IEnumerable<int> regionIds)
    {
        var valid = repository.GetBodyRegions().Select(x => x.Id).ToHashSet();
        if (regionIds.Any(x => !valid.Contains(x))) throw new ValidationException("Seçilen bölgelerden biri mevcut değil.");
    }

    private BodyMapDto BuildMap(DateOnly start, DateOnly end, IReadOnlyList<RegionPoints> points)
    {
        var totals = points.ToDictionary(x => x.RegionId, x => x.Points);
        var max = totals.Count == 0 ? 0 : totals.Values.Max();
        var regions = repository.GetBodyRegions().Select(x =>
        {
            var value = totals.GetValueOrDefault(x.Id);
            return new RegionScoreDto(x.Id, x.Code, x.Name, value, GetLevel(value, max));
        }).ToArray();
        // Denge puanı = ortalama / en yüksek x 100. Bütün bölgeler eşit çalışırsa 100 olur.
        var balance = max == 0 ? 0 : (int)Math.Round(regions.Average(x => x.Points) / max * 100);
        return new BodyMapDto(start, end, balance, regions);
    }

    private static int GetLevel(int value, int max)
    {
        if (value == 0) return 0;
        if (value * 3 <= max) return 1;
        if (value * 3 <= max * 2) return 2;
        return 3;
    }

    private static void CheckDays(int days)
    {
        if (days < 7 || days > 365) throw new ValidationException("Gün sayısı 7-365 arasında olmalıdır.");
    }
}
