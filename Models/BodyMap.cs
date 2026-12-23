namespace StudioManagement.Models;

// Vücut haritasının veritabanı kayıtları.
public record BodyRegion(int Id, string Code, string Name);

// Ders türünün bir bölgeyi çalıştırma gücü: 1 hafif, 2 orta, 3 yoğun.
public record LessonEffect(int LessonTypeId, int RegionId, int Intensity);

// Kind: "focus" (geliştirmek istiyor) veya "care" (dikkat edilecek).
public record MemberRegion(int MemberId, int RegionId, string Kind);

// Bir üyenin bir bölgede topladığı puan.
public record RegionPoints(int MemberId, int RegionId, int Points);
