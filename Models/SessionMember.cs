namespace StudioManagement.Models;

// Üyeyi belirli bir oturuma bağlar (oturumun katılımcısı).
public record SessionMember(
    int SessionId,
    int MemberId,
    bool Attended = false);
