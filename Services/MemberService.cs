using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üye profillerini yönetir; oluşturma veya güncellemede üye adını doğrular.
public class MemberService(IStudioRepository repository)
{
    // Repository'den gelen üye kayıtlarını, ekrana gereken alanları taşıyan DTO'lara çevirir.
    public IReadOnlyList<MemberDto> GetMembers() => repository.GetMembers().Select(ToDto).ToArray();
    public MemberDto GetById(int id) => ToDto(GetRequiredMember(id));
    public MemberDto Create(MemberRequest request) => ToDto(repository.AddMember(InputRules.Name(request.Name, "Üye adı")));

    public MemberDto Update(int id, MemberRequest request)
    {
        GetRequiredMember(id);
        repository.UpdateMemberName(id, InputRules.Name(request.Name, "Üye adı"));
        return GetById(id);
    }

    // Silme ada göre değil kimliğe göre yapılır; aynı adlı diğer üye etkilenmez.
    public void Delete(int id)
    {
        GetRequiredMember(id);
        // Aidat kayıtları raporlarda kullanıldığı için üyeyle birlikte sessizce silinmez.
        if (repository.HasDues(id))
            throw new ConflictException("Bu üyenin aidat kaydı var. Önce Aidat Takibi sayfasından kayıtlarını silin.");
        repository.DeleteMember(id);
    }

    internal Member GetRequiredMember(int id) => repository.GetMember(id) ?? throw new KeyNotFoundException("Üye bulunamadı.");
    private static MemberDto ToDto(Member member) => new(member.Id, member.Name);
}
