using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Varsayılan aylık aidatı ve her aya ait gerçek ödeme kaydını ayrı yönetir.
public class MembershipFeeService(IStudioRepository repository, MemberService members, StudioClock clock)
{
    public MonthlyFeeDto GetMonthlyFee(int id) => new(id, members.GetRequiredMember(id).MonthlyFee, "TRY");

    // Aylık aidat tutarını değiştirir; örneğin Aralık ayına ait bir ödeme kaydı oluşturmaz.
    public MonthlyFeeDto UpdateMonthlyFee(int id, MonthlyFeeRequest request)
    {
        members.GetRequiredMember(id);
        repository.UpdateMonthlyFee(id, InputRules.Money(request.MonthlyFee, "Aylık aidat"));
        return GetMonthlyFee(id);
    }

    public MembershipDueDto GetDue(int id, string period)
    {
        var member = members.GetRequiredMember(id);
        ValidatePeriod(period);
        var due = repository.GetDue(id, period);
        // Kayıt yoksa sadece önerilen tutar gösterilir; ödeme yapılmış sayılmaz.
        return new MembershipDueDto(id, period, due?.Amount ?? member.MonthlyFee,
            due?.IsPaid ?? false, due is not null, due?.PaidDate, "TRY");
    }

    public MembershipDueDto UpdateDue(int id, string period, MembershipDueRequest request)
    {
        members.GetRequiredMember(id);
        ValidatePeriod(period);
        var amount = InputRules.Money(request.Amount, "Dönem tutarı");
        if (request.IsPaid is null) throw new ValidationException("isPaid alanı zorunludur.");
        // Zaten ödenmiş kaydın ödeme günü korunur; bekleyen kayıt ödenince bugün yazılır.
        DateOnly? paidDate = request.IsPaid.Value ? repository.GetDue(id, period)?.PaidDate ?? clock.Today : null;
        repository.SaveDue(new MembershipDue(id, period, amount, request.IsPaid.Value, paidDate));
        return GetDue(id, period);
    }

    // Seçilen dönemdeki bütün üyelerin aidat kayıtları.
    public IReadOnlyList<DueListDto> GetDues(string period)
    {
        ValidatePeriod(period);
        var names = repository.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        return repository.GetDues(period)
            .Select(x => new DueListDto(x.MemberId, names.GetValueOrDefault(x.MemberId, ""), x.Period, x.Amount, x.IsPaid, x.PaidDate))
            .ToArray();
    }

    public MembershipDueDto CreateDue(CreateDueRequest request)
    {
        members.GetRequiredMember(request.MemberId);
        ValidatePeriod(request.Period);
        if (repository.GetDue(request.MemberId, request.Period) is not null)
            throw new ConflictException("Bu üyenin seçilen dönemde aidat kaydı zaten var.");
        return UpdateDue(request.MemberId, request.Period, request);
    }

    public void DeleteDue(int id, string period)
    {
        ValidatePeriod(period);
        if (repository.GetDue(id, period) is null) throw new KeyNotFoundException("Aidat kaydı bulunamadı.");
        repository.DeleteDue(id, period);
    }

    private static void ValidatePeriod(string period)
    {
        if (period.Length != 7 || !DateOnly.TryParseExact(period + "-01", "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new ValidationException("Dönem yyyy-MM biçiminde olmalıdır; örnek: 2026-12.");
    }
}
