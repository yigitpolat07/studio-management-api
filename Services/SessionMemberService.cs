using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Oturuma üye ekler, katılımcıları listeler ve yanlış kaydı kaldırır.
public class SessionMemberService(IStudioRepository repository, SessionService sessions, MemberService members)
{
    public IReadOnlyList<MemberDto> GetMembers(int sessionId)
    {
        sessions.GetById(sessionId);
        var ids = repository.GetSessionMembers(sessionId).Select(x => x.MemberId).ToHashSet();
        return members.GetMembers().Where(x => ids.Contains(x.Id)).ToArray();
    }

    public IReadOnlyList<MemberDto> Add(int sessionId, SessionMemberRequest request)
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
