using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Programı filtreler, yeni oturumun tarihini ve ilişkili kayıtlarını doğrular.
public class SessionService(IStudioRepository repository, StudioClock clock)
{
    public IReadOnlyList<TodaySessionDto> GetToday()
    {
        return ToDtos(repository.GetSessions(clock.Today))
            .Select(x => new TodaySessionDto(x.Id, x.Time, x.Lesson, x.Room, x.Trainer))
            .ToArray();
    }

    public IReadOnlyList<SessionDto> GetSessions(DateOnly? date, int? roomId)
    {
        if (roomId.HasValue && roomId <= 0)
            throw new ValidationException("Salon kimliği pozitif olmalıdır.");
        if (roomId.HasValue && !repository.GetRooms().Any(x => x.Id == roomId))
            throw new KeyNotFoundException("Salon bulunamadı.");
        return ToDtos(repository.GetSessions(date, roomId));
    }

    // Haftalık takvim için seçilen tarihin pazartesi-pazar aralığını getirir.
    public WeeklySessionsDto GetWeekly(DateOnly? date)
    {
        var week = DateRules.Week(date ?? clock.Today);
        return new WeeklySessionsDto(week.Start, week.End, ToDtos(repository.GetSessionsBetween(week.Start, week.End)));
    }

    public IReadOnlyList<SessionDto> GetBetween(DateOnly start, DateOnly end) =>
        ToDtos(repository.GetSessionsBetween(start, end));

    // Üyenin yoklamada "geldi" işaretlenen oturumları, en yenisi üstte.
    public IReadOnlyList<SessionDto> GetAttended(int memberId, DateOnly start, DateOnly end) =>
        ToDtos(repository.GetAttendedSessions(memberId, start, end));

    public bool HasStarted(SessionDto session)
    {
        var time = TimeOnly.ParseExact(session.Time, "HH.mm", CultureInfo.InvariantCulture);
        return session.Date.ToDateTime(time) <= clock.Now;
    }

    public SessionDto GetById(int id) => ToDto(repository.GetSession(id)
        ?? throw new KeyNotFoundException("Oturum bulunamadı."));

    public SessionDto Create(SessionRequest request)
    {
        var session = ValidateAndMap(0, request);
        return ToDto(repository.AddSession(session));
    }

    public SessionDto Update(int id, SessionRequest request)
    {
        if (repository.GetSession(id) is null) throw new KeyNotFoundException("Oturum bulunamadı.");
        var session = ValidateAndMap(id, request);
        repository.UpdateSession(session);
        return ToDto(session);
    }

    // Oturum silinince yalnızca o oturumun katılımcı kayıtları da silinir; üyeler kalır.
    public void Delete(int id)
    {
        if (repository.GetSession(id) is null) throw new KeyNotFoundException("Oturum bulunamadı.");
        repository.DeleteSession(id);
    }

    private Session ValidateAndMap(int id, SessionRequest request)
    {
        if (request.Date is null || request.Date == DateOnly.MinValue)
            throw new ValidationException("Geçerli bir tarih girin (yyyy-MM-dd).");
        if (!TimeOnly.TryParseExact(request.Time, "HH.mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            throw new ValidationException("Saat HH.mm biçiminde olmalıdır; örnek: 17.00.");
        if (!repository.GetLessonTypes().Any(x => x.Id == request.LessonTypeId))
            throw new ValidationException("Seçilen ders türü mevcut değil.");
        if (!repository.GetRooms().Any(x => x.Id == request.RoomId))
            throw new ValidationException("Seçilen salon mevcut değil.");
        if (repository.GetTrainer(request.TrainerId) is null)
            throw new ValidationException("Seçilen eğitmen mevcut değil.");
        return new Session(id, request.Date.Value, time, request.LessonTypeId, request.RoomId, request.TrainerId);
    }

    private SessionDto ToDto(Session session) => ToDtos([session])[0];

    // Oturum kimliklerle saklanır; ekranda ders, salon ve eğitmen adları da gerekir.
    // Listeler her oturum için değil bir kez okunur; böylece sorgu sayısı oturum sayısıyla artmaz.
    private IReadOnlyList<SessionDto> ToDtos(IReadOnlyList<Session> sessions)
    {
        var lessons = repository.GetLessonTypes().ToDictionary(x => x.Id, x => x.Name);
        var rooms = repository.GetRooms().ToDictionary(x => x.Id, x => x.Name);
        var trainers = repository.GetTrainers().ToDictionary(x => x.Id, x => x.Name);
        return sessions.Select(x => new SessionDto(x.Id, x.Date, x.Time.ToString("HH.mm", CultureInfo.InvariantCulture),
            x.LessonTypeId, lessons[x.LessonTypeId], x.RoomId, rooms[x.RoomId], x.TrainerId, trainers[x.TrainerId])).ToArray();
    }
}
