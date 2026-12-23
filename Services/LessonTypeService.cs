using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türlerini yönetir; kullanılan ders türünün silinmesini engeller.
public class LessonTypeService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetLessonTypes()
    {
        return repository.GetLessonTypes()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public LookupDto Create(NameRequest request)
    {
        var lessonType = repository.AddLessonType(InputRules.Name(request.Name, "Ders türü adı"));
        return new LookupDto(lessonType.Id, lessonType.Name);
    }

    public LookupDto Update(int id, NameRequest request)
    {
        CheckExists(id);
        var name = InputRules.Name(request.Name, "Ders türü adı");
        repository.UpdateLessonType(id, name);
        return new LookupDto(id, name);
    }

    public void Delete(int id)
    {
        CheckExists(id);
        if (repository.GetSessions().Any(x => x.LessonTypeId == id))
            throw new ConflictException("Bu ders türüne bağlı oturum var. Önce oturumları değiştirin veya silin.");
        if (repository.HasEnrollments(id))
            throw new ConflictException("Bu ders türüne kayıtlı üye var. Önce Ders Kayıtları sayfasından kaydı kaldırın.");
        repository.DeleteLessonType(id);
    }

    private void CheckExists(int id)
    {
        if (!repository.GetLessonTypes().Any(x => x.Id == id)) throw new KeyNotFoundException("Ders türü bulunamadı.");
    }
}
