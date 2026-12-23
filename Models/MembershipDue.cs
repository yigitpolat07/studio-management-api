namespace StudioManagement.Models;

// Üyenin belirli bir aya ait ödeme tutarını, durumunu ve ödendiyse ödeme gününü temsil eder.
public record MembershipDue(
    int MemberId,
    string Period,
    decimal Amount,
    bool IsPaid,
    DateOnly? PaidDate = null);
