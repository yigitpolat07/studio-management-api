namespace StudioManagement.Models;

// Full Body gibi bir ders türünün kimliğini ve adını taşır; tarih veya saat içermez.
public record LessonType(
    int Id,
    string Name);
