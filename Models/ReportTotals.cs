namespace StudioManagement.Models;

// Rapor sorgusunun veritabanında hesaplanan toplamlarını taşır.
public record ReportTotals(
    decimal WeekCollected,
    decimal MonthCollected,
    decimal Pending);
