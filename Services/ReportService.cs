using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Tahsilatı ve bekleyen aidatı ayrı hesaplar.
// Performans: toplamları veritabanı SUM ile bulur; bütün aidatlar API'ye çekilip tek tek toplanmaz.
public class ReportService(IStudioRepository repository, StudioClock clock)
{
    public ReportDto GetReport(DateOnly? date)
    {
        var day = date ?? clock.Today;
        var week = DateRules.Week(day);
        var month = DateRules.Month(day);

        var totals = repository.GetReportTotals(week.Start, week.End, month.Start, month.End);
        var names = repository.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        var payments = repository.GetPaidDues(month.Start, month.End).Select(x => ToDto(x, names)).ToArray();
        var pendingDues = repository.GetPendingDues().Select(x => ToDto(x, names)).ToArray();

        return new ReportDto(week.Start, week.End, month.Start, month.End,
            totals.WeekCollected, totals.MonthCollected, totals.Pending, payments, pendingDues, "TRY");
    }

    private static DueListDto ToDto(MembershipDue due, Dictionary<int, string> names) =>
        new(due.MemberId, names.GetValueOrDefault(due.MemberId, ""), due.Period, due.Amount, due.IsPaid, due.PaidDate);
}
