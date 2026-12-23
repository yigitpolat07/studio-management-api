using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Oturuma üye ekler, katılımcıları listeler ve yanlış kaydı kaldırır.
public class SessionMemberService(IStudioRepository repository, SessionService sessions, MemberService members)
{
    public IReadOnlyList<SessionMemberDto> GetMembers(int sessionId)
    {
        sessions.GetById(sessionId);
        var names = members.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        return repository.GetSessionMembers(sessionId)
            .Select(x => new SessionMemberDto(x.MemberId, names.GetValueOrDefault(x.MemberId, ""), x.Attended)).ToArray();
    }

    // Yoklama: vücut haritası yalnızca "geldi" işaretli kayıtları sayar.
    public IReadOnlyList<SessionMemberDto> UpdateAttendance(int sessionId, int memberId, AttendanceRequest request)
    {
        var session = sessions.GetById(sessionId);
        if (request.Attended is null) throw new ValidationException("Yoklama bilgisi zorunludur.");
        if (!repository.GetSessionMembers(sessionId).Any(x => x.MemberId == memberId))
            throw new KeyNotFoundException("Bu üye oturuma kayıtlı değil.");
        if (request.Attended.Value && !sessions.HasStarted(session))
            throw new ConflictException("Başlamamış oturum için yoklama alınamaz.");
        repository.UpdateAttendance(new SessionMember(sessionId, memberId, request.Attended.Value));
        return GetMembers(sessionId);
    }

    public IReadOnlyList<SessionMemberDto> Add(int sessionId, SessionMemberRequest request)
    {
        sessions.GetById(sessionId);
        members.GetRequiredMember(request.MemberId);
        if (repository.GetSessionMembers(sessionId).Any(x => x.MemberId == request.MemberId))
            throw new ConflictException("Bu üye oturuma zaten kayıtlı.");
        repository.AddSessionMember(new SessionMember(sessionId, request.MemberId));
        return GetMembers(sessionId);
    }

    // Yalnızca aradaki kayıt silinir; üye ve oturum yerinde kalır.
    public void Delete(int sessionId, int memberId)
    {
        if (!repository.GetSessionMembers(sessionId).Any(x => x.MemberId == memberId))
            throw new KeyNotFoundException("Bu üye oturuma kayıtlı değil.");
        repository.DeleteSessionMember(new SessionMember(sessionId, memberId));
    }
}
