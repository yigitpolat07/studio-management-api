using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri okumak veya yazmak için hangi metotların kullanılacağını tanımlar.
// Servis aynı metotları çağırır; verinin bellekten mi veritabanından mı geldiğini bilmez.
public interface IStudioRepository
{
    // Salon, eğitmen ve ders türü
    IReadOnlyList<Room> GetRooms();
    Room AddRoom(string name);
    void UpdateRoom(int id, string name);
    void DeleteRoom(int id);
    IReadOnlyList<Trainer> GetTrainers();
    Trainer? GetTrainer(int id);
    Trainer AddTrainer(string name);
    void UpdateTrainer(Trainer trainer);
    void DeleteTrainer(int id);
    IReadOnlyList<LessonType> GetLessonTypes();
    LessonType AddLessonType(string name);
    void UpdateLessonType(int id, string name);
    void DeleteLessonType(int id);

    // Ders programı
    IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null);
    Session? GetSession(int id);
    Session AddSession(Session session);
    void UpdateSession(Session session);
    void DeleteSession(int id);
    IReadOnlyList<Session> GetSessionsBetween(DateOnly start, DateOnly end);

    // Oturum katılımcıları
    IReadOnlyList<SessionMember> GetSessionMembers(int sessionId);
    void AddSessionMember(SessionMember item);
    void DeleteSessionMember(SessionMember item);

    // Üye ve aylık aidat tutarı
    IReadOnlyList<Member> GetMembers();
    Member? GetMember(int id);
    Member AddMember(string name);
    void UpdateMemberName(int id, string name);
    void UpdateMonthlyFee(int id, decimal amount);
    void DeleteMember(int id);

    // Üye ders kayıtları
    IReadOnlyList<Enrollment> GetEnrollments(int memberId);
    void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds);
    bool HasEnrollments(int lessonTypeId);

    // Aylık ödeme kayıtları
    MembershipDue? GetDue(int memberId, string period);
    void SaveDue(MembershipDue due);
    void DeleteDue(int memberId, string period);
    bool HasDues(int memberId);
    IReadOnlyList<MembershipDue> GetDues(string period);

    // Raporlar
    ReportTotals GetReportTotals(DateOnly weekStart, DateOnly weekEnd, DateOnly monthStart, DateOnly monthEnd);
    IReadOnlyList<MembershipDue> GetPaidDues(DateOnly start, DateOnly end);
    IReadOnlyList<MembershipDue> GetPendingDues();
}
