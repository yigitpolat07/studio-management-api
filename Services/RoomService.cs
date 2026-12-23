using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonları yönetir; oturumu olan salonun silinmesini engeller.
public class RoomService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetRooms()
    {
        return repository.GetRooms()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public LookupDto Create(NameRequest request)
    {
        var room = repository.AddRoom(InputRules.Name(request.Name, "Salon adı"));
        return new LookupDto(room.Id, room.Name);
    }

    public LookupDto Update(int id, NameRequest request)
    {
        CheckExists(id);
        var name = InputRules.Name(request.Name, "Salon adı");
        repository.UpdateRoom(id, name);
        return new LookupDto(id, name);
    }

    public void Delete(int id)
    {
        CheckExists(id);
        var count = repository.GetSessions(roomId: id).Count;
        if (count > 0)
            throw new ConflictException($"Bu salona bağlı {count} oturum var. Önce oturumları başka salona taşıyın veya silin.");
        repository.DeleteRoom(id);
    }

    private void CheckExists(int id)
    {
        if (!repository.GetRooms().Any(x => x.Id == id)) throw new KeyNotFoundException("Salon bulunamadı.");
    }
}
