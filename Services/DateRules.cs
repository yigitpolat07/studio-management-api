using System.ComponentModel.DataAnnotations;

namespace StudioManagement.Services;

// Haftalık takvim ve raporlar aynı hafta/ay hesabını kullanır. Hafta pazartesi başlar.
public static class DateRules
{
    public static (DateOnly Start, DateOnly End) Week(DateOnly date)
    {
        CheckYear(date);
        var daysFromMonday = ((int)date.DayOfWeek + 6) % 7;
        var start = date.AddDays(-daysFromMonday);
        return (start, start.AddDays(6));
    }

    public static (DateOnly Start, DateOnly End) Month(DateOnly date)
    {
        CheckYear(date);
        var start = new DateOnly(date.Year, date.Month, 1);
        return (start, start.AddMonths(1).AddDays(-1));
    }

    private static void CheckYear(DateOnly date)
    {
        if (date.Year < 2000 || date.Year > 2100)
            throw new ValidationException("Tarih 2000-2100 yılları arasında olmalıdır.");
    }
}
