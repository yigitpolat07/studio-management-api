using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Eğitmenleri ve saatlik ücretlerini yönetir; oturumu olan eğitmenin silinmesini engeller.
public class TrainerService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetTrainers()
    {
        return repository.GetTrainers()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    // Yeni eğitmenin ücreti 0 başlar; ücret formundan güncellenir.
    public LookupDto Create(NameRequest request)
    {
        var trainer = repository.AddTrainer(InputRules.Name(request.Name, "Eğitmen adı"));
        return new LookupDto(trainer.Id, trainer.Name);
    }

    public LookupDto Update(int id, NameRequest request)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        var name = InputRules.Name(request.Name, "Eğitmen adı");
        repository.UpdateTrainer(trainer with { Name = name });
        return new LookupDto(id, name);
    }

    public void Delete(int id)
    {
        if (repository.GetTrainer(id) is null) throw new KeyNotFoundException("Eğitmen bulunamadı.");
        if (repository.GetSessions().Any(x => x.TrainerId == id))
            throw new ConflictException("Bu eğitmene bağlı oturum var. Önce oturumlara başka eğitmen atayın veya oturumları silin.");
        repository.DeleteTrainer(id);
    }

    public TrainerFeeDto GetTrainerFee(int id)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        return new TrainerFeeDto(trainer.Id, trainer.HourlyFee, "TRY");
    }

    public TrainerFeeDto UpdateTrainerFee(int id, TrainerFeeRequest request)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        var amount = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        repository.UpdateTrainer(trainer with { HourlyFee = amount });
        return GetTrainerFee(id);
    }
}
