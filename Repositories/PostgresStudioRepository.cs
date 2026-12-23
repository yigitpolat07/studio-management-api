using Npgsql;
using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Kayıtları kalıcı saklamak için aynı veri işlemlerini PostgreSQL’de yürütür.
// Aynı sözleşme ve modeller: Controller / Service / DTO katmanları değişmez.
public class PostgresStudioRepository(NpgsqlDataSource dataSource) : IStudioRepository
{
    public void CheckConnection()
    {
        using var command = dataSource.CreateCommand("""
            SELECT id, name FROM studio.salonlar LIMIT 0;
            SELECT id, name, hourly_fee FROM studio.egitmenler LIMIT 0;
            SELECT id, name FROM studio.ders_turleri LIMIT 0;
            SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.oturumlar LIMIT 0;
            SELECT id, name, monthly_fee FROM studio.uyeler LIMIT 0;
            SELECT member_id, lesson_type_id FROM studio.ders_kayitlari LIMIT 0;
            SELECT member_id, period, amount, is_paid, paid_date FROM studio.aidatlar LIMIT 0;
            SELECT session_id, member_id, attended FROM studio.oturum_katilimcilari LIMIT 0;
            SELECT id, code, name FROM studio.kas_bolgeleri LIMIT 0;
            SELECT lesson_type_id, region_id, intensity FROM studio.ders_etkileri LIMIT 0;
            SELECT member_id, region_id, kind FROM studio.uye_bolgeleri LIMIT 0;
            """);
        command.ExecuteNonQuery();
    }

    // Salon, eğitmen ve ders türü
    public IReadOnlyList<Room> GetRooms() => Query("SELECT id, name FROM studio.salonlar ORDER BY id",
        ReadRoom);
    public Room AddRoom(string name) => Query("INSERT INTO studio.salonlar (name) VALUES (@name) RETURNING id, name",
        ReadRoom, ("name", name)).Single();
    public void UpdateRoom(int id, string name) => Update("UPDATE studio.salonlar SET name = @name WHERE id = @id",
        ("name", name), ("id", id));
    public void DeleteRoom(int id) => Update("DELETE FROM studio.salonlar WHERE id = @id", ("id", id));
    public IReadOnlyList<Trainer> GetTrainers() => Query("SELECT id, name, hourly_fee FROM studio.egitmenler ORDER BY id", ReadTrainer);
    public Trainer? GetTrainer(int id) => Query("SELECT id, name, hourly_fee FROM studio.egitmenler WHERE id = @id",
        ReadTrainer, ("id", id)).SingleOrDefault();
    public Trainer AddTrainer(string name) => Query("""
        INSERT INTO studio.egitmenler (name, hourly_fee) VALUES (@name, 0) RETURNING id, name, hourly_fee
        """, ReadTrainer, ("name", name)).Single();
    public void UpdateTrainer(Trainer trainer) => Update("UPDATE studio.egitmenler SET name = @name, hourly_fee = @fee WHERE id = @id",
        ("name", trainer.Name), ("fee", trainer.HourlyFee), ("id", trainer.Id));
    public void DeleteTrainer(int id) => Update("DELETE FROM studio.egitmenler WHERE id = @id", ("id", id));
    public IReadOnlyList<LessonType> GetLessonTypes() => Query("SELECT id, name FROM studio.ders_turleri ORDER BY id",
        ReadLessonType);
    public LessonType AddLessonType(string name) => Query("INSERT INTO studio.ders_turleri (name) VALUES (@name) RETURNING id, name",
        ReadLessonType, ("name", name)).Single();
    public void UpdateLessonType(int id, string name) => Update("UPDATE studio.ders_turleri SET name = @name WHERE id = @id",
        ("name", name), ("id", id));
    public void DeleteLessonType(int id) => Update("DELETE FROM studio.ders_turleri WHERE id = @id", ("id", id));

    // Ders programı
    public IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null)
    {
        var sql = "SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.oturumlar WHERE true";
        var parameters = new List<(string, object)>();
        if (date.HasValue) { sql += " AND session_date = @date"; parameters.Add(("date", date.Value)); }
        if (roomId.HasValue) { sql += " AND room_id = @room"; parameters.Add(("room", roomId.Value)); }
        return Query(sql + " ORDER BY session_date, start_time, id", ReadSession, parameters.ToArray());
    }
    public Session? GetSession(int id) => Query("""
        SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id
        FROM studio.oturumlar WHERE id = @id
        """, ReadSession, ("id", id)).SingleOrDefault();
    public Session AddSession(Session session) => Query("""
        INSERT INTO studio.oturumlar (session_date, start_time, lesson_type_id, room_id, trainer_id)
        VALUES (@date, @time, @lesson, @room, @trainer)
        RETURNING id, session_date, start_time, lesson_type_id, room_id, trainer_id
        """, ReadSession, ("date", session.Date), ("time", session.Time), ("lesson", session.LessonTypeId),
        ("room", session.RoomId), ("trainer", session.TrainerId)).Single();
    public void UpdateSession(Session session) => Update("""
        UPDATE studio.oturumlar SET session_date = @date, start_time = @time,
        lesson_type_id = @lesson, room_id = @room, trainer_id = @trainer WHERE id = @id
        """, ("date", session.Date), ("time", session.Time), ("lesson", session.LessonTypeId),
        ("room", session.RoomId), ("trainer", session.TrainerId), ("id", session.Id));
    public void DeleteSession(int id) => Update("DELETE FROM studio.oturumlar WHERE id = @id", ("id", id));
    public IReadOnlyList<Session> GetSessionsBetween(DateOnly start, DateOnly end) => Query("""
        SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.oturumlar
        WHERE session_date BETWEEN @start AND @end ORDER BY session_date, start_time, id
        """, ReadSession, ("start", start), ("end", end));

    // Oturum katılımcıları
    public IReadOnlyList<SessionMember> GetSessionMembers(int sessionId) => Query(
        "SELECT session_id, member_id, attended FROM studio.oturum_katilimcilari WHERE session_id = @id ORDER BY member_id",
        row => new SessionMember(row.GetInt32(0), row.GetInt32(1), row.GetBoolean(2)), ("id", sessionId));
    public void AddSessionMember(SessionMember item) => Update(
        "INSERT INTO studio.oturum_katilimcilari (session_id, member_id) VALUES (@session, @member)",
        ("session", item.SessionId), ("member", item.MemberId));
    public void DeleteSessionMember(SessionMember item) => Update(
        "DELETE FROM studio.oturum_katilimcilari WHERE session_id = @session AND member_id = @member",
        ("session", item.SessionId), ("member", item.MemberId));

    // Üye ve aylık aidat tutarı
    public IReadOnlyList<Member> GetMembers() => Query("SELECT id, name, monthly_fee FROM studio.uyeler ORDER BY id", ReadMember);
    public Member? GetMember(int id) => Query("SELECT id, name, monthly_fee FROM studio.uyeler WHERE id = @id",
        ReadMember, ("id", id)).SingleOrDefault();
    public Member AddMember(string name) => Query("""
        INSERT INTO studio.uyeler (name, monthly_fee) VALUES (@name, 0)
        RETURNING id, name, monthly_fee
        """, ReadMember, ("name", name)).Single();
    public void UpdateMemberName(int id, string name) => Update("UPDATE studio.uyeler SET name = @name WHERE id = @id",
        ("name", name), ("id", id));
    public void UpdateMonthlyFee(int id, decimal amount) => Update("UPDATE studio.uyeler SET monthly_fee = @amount WHERE id = @id",
        ("amount", amount), ("id", id));
    // Ders ve oturum kayıtları veritabanındaki ON DELETE CASCADE ile birlikte silinir.
    public void DeleteMember(int id) => Update("DELETE FROM studio.uyeler WHERE id = @id", ("id", id));

    // Üye ders kayıtları
    public IReadOnlyList<Enrollment> GetEnrollments(int memberId) => Query("""
        SELECT member_id, lesson_type_id FROM studio.ders_kayitlari WHERE member_id = @id ORDER BY lesson_type_id
        """, row => new Enrollment(row.GetInt32(0), row.GetInt32(1)), ("id", memberId));

    public void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        // Aynı üyenin iki eşzamanlı değişikliği birbirinin derslerini karıştırmaz.
        using var memberLock = new NpgsqlCommand("SELECT id FROM studio.uyeler WHERE id = @id FOR UPDATE", connection, transaction);
        memberLock.Parameters.AddWithValue("id", memberId);
        if (memberLock.ExecuteScalar() is null) throw new KeyNotFoundException("Üye bulunamadı.");
        using var delete = new NpgsqlCommand("DELETE FROM studio.ders_kayitlari WHERE member_id = @id", connection, transaction);
        delete.Parameters.AddWithValue("id", memberId);
        delete.ExecuteNonQuery();
        foreach (var lessonId in lessonTypeIds)
        {
            using var insert = new NpgsqlCommand("INSERT INTO studio.ders_kayitlari (member_id, lesson_type_id) VALUES (@member, @lesson)", connection, transaction);
            insert.Parameters.AddWithValue("member", memberId);
            insert.Parameters.AddWithValue("lesson", lessonId);
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
    }
    public bool HasEnrollments(int lessonTypeId) => Query(
        "SELECT EXISTS (SELECT 1 FROM studio.ders_kayitlari WHERE lesson_type_id = @id)",
        row => row.GetBoolean(0), ("id", lessonTypeId)).Single();

    // Aylık ödeme kayıtları
    public MembershipDue? GetDue(int memberId, string period) => Query("""
        SELECT member_id, period, amount, is_paid, paid_date FROM studio.aidatlar
        WHERE member_id = @id AND period = @period
        """, ReadDue, ("id", memberId), ("period", period)).SingleOrDefault();
    public void SaveDue(MembershipDue due) => Update("""
        INSERT INTO studio.aidatlar (member_id, period, amount, is_paid, paid_date)
        VALUES (@id, @period, @amount, @paid, @paidDate)
        ON CONFLICT (member_id, period) DO UPDATE
        SET amount = EXCLUDED.amount, is_paid = EXCLUDED.is_paid, paid_date = EXCLUDED.paid_date
        """, ("id", due.MemberId), ("period", due.Period), ("amount", due.Amount), ("paid", due.IsPaid),
        ("paidDate", due.PaidDate ?? (object)DBNull.Value));
    public void DeleteDue(int memberId, string period) => Update(
        "DELETE FROM studio.aidatlar WHERE member_id = @id AND period = @period", ("id", memberId), ("period", period));
    public bool HasDues(int memberId) => Query(
        "SELECT EXISTS (SELECT 1 FROM studio.aidatlar WHERE member_id = @id)",
        row => row.GetBoolean(0), ("id", memberId)).Single();
    public IReadOnlyList<MembershipDue> GetDues(string period) => Query("""
        SELECT member_id, period, amount, is_paid, paid_date FROM studio.aidatlar
        WHERE period = @period ORDER BY member_id
        """, ReadDue, ("period", period));

    // Raporlar: üç toplam tek sorguda, veritabanında hesaplanır.
    public ReportTotals GetReportTotals(DateOnly weekStart, DateOnly weekEnd, DateOnly monthStart, DateOnly monthEnd) => Query("""
        SELECT
            COALESCE(SUM(amount) FILTER (WHERE paid_date BETWEEN @weekStart AND @weekEnd), 0),
            COALESCE(SUM(amount) FILTER (WHERE paid_date BETWEEN @monthStart AND @monthEnd), 0),
            COALESCE(SUM(amount) FILTER (WHERE NOT is_paid), 0)
        FROM studio.aidatlar
        """, row => new ReportTotals(row.GetDecimal(0), row.GetDecimal(1), row.GetDecimal(2)),
        ("weekStart", weekStart), ("weekEnd", weekEnd), ("monthStart", monthStart), ("monthEnd", monthEnd)).Single();
    public IReadOnlyList<MembershipDue> GetPaidDues(DateOnly start, DateOnly end) => Query("""
        SELECT member_id, period, amount, is_paid, paid_date FROM studio.aidatlar
        WHERE paid_date BETWEEN @start AND @end ORDER BY paid_date, member_id
        """, ReadDue, ("start", start), ("end", end));
    public IReadOnlyList<MembershipDue> GetPendingDues() => Query("""
        SELECT member_id, period, amount, is_paid, paid_date FROM studio.aidatlar
        WHERE NOT is_paid ORDER BY period, member_id
        """, ReadDue);

    private List<T> Query<T>(string sql, Func<NpgsqlDataReader, T> map, params (string Name, object Value)[] parameters)
    {
        using var command = CreateCommand(sql, parameters);
        using var reader = command.ExecuteReader();
        var results = new List<T>();
        while (reader.Read()) results.Add(map(reader));
        return results;
    }
    private void Update(string sql, params (string Name, object Value)[] parameters)
    {
        using var command = CreateCommand(sql, parameters);
        if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
    private NpgsqlCommand CreateCommand(string sql, (string Name, object Value)[] parameters)
    {
        var command = dataSource.CreateCommand(sql);
        foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        return command;
    }
    private static Room ReadRoom(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1));
    private static LessonType ReadLessonType(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1));
    private static MembershipDue ReadDue(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2),
        row.GetBoolean(3), row.IsDBNull(4) ? null : row.GetFieldValue<DateOnly>(4));
    private static Trainer ReadTrainer(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2));
    private static Member ReadMember(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2));
    private static Session ReadSession(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetFieldValue<DateOnly>(1),
        row.GetFieldValue<TimeOnly>(2), row.GetInt32(3), row.GetInt32(4), row.GetInt32(5));

    // Yoklama
    public void UpdateAttendance(SessionMember item) => Update(
        "UPDATE studio.oturum_katilimcilari SET attended = @attended WHERE session_id = @session AND member_id = @member",
        ("attended", item.Attended), ("session", item.SessionId), ("member", item.MemberId));
    public IReadOnlyList<int> GetMemberSessionIds(int memberId) => Query(
        "SELECT session_id FROM studio.oturum_katilimcilari WHERE member_id = @id", row => row.GetInt32(0), ("id", memberId));
    public IReadOnlyList<Session> GetAttendedSessions(int memberId, DateOnly start, DateOnly end) => Query("""
        SELECT s.id, s.session_date, s.start_time, s.lesson_type_id, s.room_id, s.trainer_id
        FROM studio.oturum_katilimcilari sm JOIN studio.oturumlar s ON s.id = sm.session_id
        WHERE sm.member_id = @id AND sm.attended AND s.session_date BETWEEN @start AND @end
        ORDER BY s.session_date DESC, s.start_time DESC
        """, ReadSession, ("id", memberId), ("start", start), ("end", end));

    // Vücut haritası
    public IReadOnlyList<BodyRegion> GetBodyRegions() => Query("SELECT id, code, name FROM studio.kas_bolgeleri ORDER BY id",
        row => new BodyRegion(row.GetInt32(0), row.GetString(1), row.GetString(2)));
    public IReadOnlyList<LessonEffect> GetLessonEffects() => Query(
        "SELECT lesson_type_id, region_id, intensity FROM studio.ders_etkileri ORDER BY lesson_type_id, region_id",
        row => new LessonEffect(row.GetInt32(0), row.GetInt32(1), row.GetInt32(2)));
    public void ReplaceLessonEffects(int lessonTypeId, IReadOnlyList<LessonEffect> effects)
    {
        // Silme ve ekleme aynı transaction'da: hata olursa eski liste geri gelir.
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var delete = new NpgsqlCommand("DELETE FROM studio.ders_etkileri WHERE lesson_type_id = @id", connection, transaction);
        delete.Parameters.AddWithValue("id", lessonTypeId);
        delete.ExecuteNonQuery();
        foreach (var effect in effects)
        {
            using var insert = new NpgsqlCommand("INSERT INTO studio.ders_etkileri (lesson_type_id, region_id, intensity) VALUES (@lesson, @region, @intensity)", connection, transaction);
            insert.Parameters.AddWithValue("lesson", effect.LessonTypeId);
            insert.Parameters.AddWithValue("region", effect.RegionId);
            insert.Parameters.AddWithValue("intensity", effect.Intensity);
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
    }
    public IReadOnlyList<MemberRegion> GetMemberRegions(int memberId) => Query(
        "SELECT member_id, region_id, kind FROM studio.uye_bolgeleri WHERE member_id = @id ORDER BY region_id",
        row => new MemberRegion(row.GetInt32(0), row.GetInt32(1), row.GetString(2)), ("id", memberId));
    public void ReplaceMemberRegions(int memberId, IReadOnlyList<MemberRegion> regions)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var delete = new NpgsqlCommand("DELETE FROM studio.uye_bolgeleri WHERE member_id = @id", connection, transaction);
        delete.Parameters.AddWithValue("id", memberId);
        delete.ExecuteNonQuery();
        foreach (var region in regions)
        {
            using var insert = new NpgsqlCommand("INSERT INTO studio.uye_bolgeleri (member_id, region_id, kind) VALUES (@member, @region, @kind)", connection, transaction);
            insert.Parameters.AddWithValue("member", region.MemberId);
            insert.Parameters.AddWithValue("region", region.RegionId);
            insert.Parameters.AddWithValue("kind", region.Kind);
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    // Puanlar veritabanında toplanır: gelinen her ders, bölgeye yoğunluğu kadar puan ekler.
    public IReadOnlyList<RegionPoints> GetMemberPoints(DateOnly start, DateOnly end, int? memberId = null) => Query("""
        SELECT sm.member_id, e.region_id, SUM(e.intensity)::int
        FROM studio.oturum_katilimcilari sm
        JOIN studio.oturumlar s ON s.id = sm.session_id
        JOIN studio.ders_etkileri e ON e.lesson_type_id = s.lesson_type_id
        WHERE sm.attended AND s.session_date BETWEEN @start AND @end AND (@all OR sm.member_id = @member)
        GROUP BY sm.member_id, e.region_id
        """, ReadPoints, ("start", start), ("end", end), ("all", memberId is null), ("member", memberId ?? 0));
    public IReadOnlyList<RegionPoints> GetProgramPoints(DateOnly start, DateOnly end) => Query("""
        SELECT 0, e.region_id, SUM(e.intensity)::int
        FROM studio.oturumlar s JOIN studio.ders_etkileri e ON e.lesson_type_id = s.lesson_type_id
        WHERE s.session_date BETWEEN @start AND @end GROUP BY e.region_id
        """, ReadPoints, ("start", start), ("end", end));
    private static RegionPoints ReadPoints(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetInt32(1), row.GetInt32(2));
}
