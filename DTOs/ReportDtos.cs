namespace StudioManagement.DTOs;

// Raporlar sayfasına giden toplamlar ve bu toplamların tarih aralıkları.
public record ReportDto(
    DateOnly WeekStart,
    DateOnly WeekEnd,
    DateOnly MonthStart,
    DateOnly MonthEnd,
    decimal WeekCollected,
    decimal MonthCollected,
    decimal Pending,
    IReadOnlyList<DueListDto> Payments,
    IReadOnlyList<DueListDto> PendingDues,
    string Currency);
