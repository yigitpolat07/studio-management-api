# Denge – Studio Management API

Yazılım Mimarisi ve İnternet Programcılığı I dersleri için hazırlanan fitness salonu yönetim API'si.
Üye, salon, eğitmen, ders türü, oturum, katılımcı, aidat ve rapor işlemlerini yapar.

**Projenin farkı – Vücut Haritası:** Her ders türünün hangi kası ne kadar çalıştırdığı kayıtlıdır. Üye derse geldikçe
kas haritası çıkar, denge puanı hesaplanır ve eksik kalan bölgeye göre sıradaki ders önerilir.

**Teknolojiler:** .NET 10 Web API, Npgsql, Supabase PostgreSQL, Swagger

- Arayüz (UI) reposu: https://github.com/yigitpolat07/studio-management-ui
- Başlangıç API reposu: https://github.com/goncakoprulu/studio-management-api
- Başlangıç UI reposu: https://github.com/goncakoprulu/studio-management-starter

## Mimari

```
React → Controller → Service → Repository → Supabase PostgreSQL
```

| Katman | Görevi |
|---|---|
| `Controllers/` | HTTP isteğini alır, servisi çağırır, HTTP yanıtını döndürür |
| `Services/` | İş kuralını ve doğrulamayı uygular (ör. oturumu olan salon silinemez) |
| `Repositories/` | SQL çalıştırır; iş kuralı içermez |
| `Models/` | Veritabanındaki kayıtları temsil eder |
| `DTOs/` | API'nin aldığı ve gönderdiği JSON'u tanımlar |

`IStudioRepository` arayüzünün iki uygulaması vardır: `PostgresStudioRepository` (Supabase, kalıcı) ve
`MockStudioRepository` (bellek, API kapanınca sıfırlanır). Hangisinin çalışacağını `Program.cs`, `Storage:Provider` ayarına göre seçer.

## Supabase kurulumu

1. Supabase'de boş bir proje açın. **SQL Editor**'da dosyaları **sırayla** ve birer kez çalıştırın:
   1. `database/01_schema.sql` – tablolar, ilişkiler, `studio_backend` rolü
   2. `database/02_seed.sql` – örnek kayıtlar
   3. `database/03_ekler.sql` – bu projede eklenen tablo, sütun ve izinler
   4. `database/04_vucut_haritasi.sql` – Vücut Haritası tabloları
   5. `database/05_harita_ornek_veri.sql` – haritayı dolduran örnek kayıtlar (isteğe bağlı)
   6. `database/06_aciklamalar.sql` – tablo açıklamaları (isteğe bağlı)
   7. `database/07_turkce_tablo_adlari.sql` – tablo adlarını Türkçe yapar (**zorunlu**, kod bu adları kullanır)
   8. `database/08_fitness.sql` – örnek salon ve dersleri fitness salonuna uyarlar

   Başlangıç projesinin ilk iki dosyasını daha önce çalıştırdıysanız `03`'ten devam edin.
   `03` çalıştıktan sonra `02` tekrar çalıştırılamaz (hata verir, veriyi bozmaz).
2. SQL Editor'da backend rolüne parola verin. Parolayı hiçbir dosyaya yazmayın:

   ```sql
   ALTER ROLE studio_backend PASSWORD '<güçlü-bir-parola>';
   ```
3. Supabase veritabanı ayarlarındaki SSL bölümünden sertifikayı indirip repo dışında bir klasöre koyun.
4. **Connect → Session pooler** bilgilerini alın ve proje klasöründe bağlantıyı kaydedin:

   ```sh
   dotnet user-secrets set "ConnectionStrings:StudioDatabase" "Host=<host>;Port=<port>;Database=postgres;Username=studio_backend.<project-ref>;Password=<parola>;SSL Mode=VerifyFull;Root Certificate=<sertifika-yolu>;Timeout=15"
   ```

Bağlantı bilgisi bilgisayarınızda user-secrets içinde kalır, GitHub'a gitmez.

## Çalıştırma

Ön koşul: .NET 10 SDK

```powershell
# Windows PowerShell
$env:Storage__Provider = "Postgres"
dotnet run --launch-profile http
```

```sh
# Mac / Linux
Storage__Provider=Postgres dotnet run --launch-profile http
```

- API: http://localhost:5050
- Swagger: http://localhost:5050/swagger/index.html

`Storage__Provider` verilmezse API bellek modunda açılır ve değişiklikler **Supabase'e yazılmaz**.

## Hazır gelenler

- Üye ekleme, listeleme, düzenleme
- Salon, eğitmen ve ders türü listeleme; eğitmen ücreti güncelleme
- Oturum ekleme, listeleme, düzenleme
- Üyenin ders türü kayıtları, aylık aidat tanımı, dönem ödemesi kaydetme
- Katmanlı yapı, `01_schema.sql`, `02_seed.sql`, Docker dosyası

## Değiştirdiklerim

- `SessionService`: ders, salon ve eğitmen adları her oturum için ayrı ayrı değil, liste başına bir kez okunur
- `MembershipFeeService`: aidat ödendi yapılınca ödeme günü (`paid_date`) kaydedilir
- `ApiExceptionFilter`: ilişkili kayıt engeli için 409 yanıtı eklendi
- `Program.cs`: CORS'a `DELETE` ve yeni servisler eklendi

## Eklediklerim

| Özellik | Endpoint | Servis metodu |
|---|---|---|
| Üye silme | `DELETE /api/members/deleteMember/{id}` | `MemberService.Delete` |
| Salon ekle/düzenle/sil | `/api/rooms/createRoom`, `updateRoom/{id}`, `deleteRoom/{id}` | `RoomService` |
| Eğitmen ekle/düzenle/sil | `/api/trainers/createTrainer`, `updateTrainer/{id}`, `deleteTrainer/{id}` | `TrainerService` |
| Ders türü ekle/düzenle/sil | `/api/lesson-types/createLessonType`, `updateLessonType/{id}`, `deleteLessonType/{id}` | `LessonTypeService` |
| Oturum silme | `DELETE /api/sessions/deleteSession/{id}` | `SessionService.Delete` |
| Oturum katılımcıları | `/api/sessions/getSessionMembers/{id}`, `addSessionMember/{id}`, `deleteSessionMember/{id}/{memberId}` | `SessionMemberService` |
| Aylık aidat listesi, ekleme, silme | `/api/dues/getDues/{period}`, `createDue`, `deleteDue/{memberId}/{period}` | `MembershipFeeService` |
| Rapor | `GET /api/reports/getReport?date=` | `ReportService.GetReport` |
| Haftalık takvim (ek özellik) | `GET /api/sessions/getWeeklySessions?date=` | `SessionService.GetWeekly` |

### Vücut Haritası (özgün özellik)

| Özellik | Endpoint | Servis metodu |
|---|---|---|
| Kas bölgeleri | `GET /api/body-map/getRegions` | `BodyMapService.GetRegions` |
| Üye haritası ve denge puanı | `GET /api/body-map/getMemberMap/{memberId}?days=30` | `BodyMapService.GetMemberMap` |
| Hedef/dikkat bölgeleri | `PUT /api/body-map/updateMemberRegions/{memberId}` | `BodyMapService.UpdateMemberRegions` |
| Ders önerisi | `GET /api/body-map/getRecommendations/{memberId}` | `RecommendationService.GetRecommendations` |
| Üyelerin denge sıralaması | `GET /api/body-map/getMemberBalances?days=30` | `BodyMapService.GetBalances` |
| Haftalık programın haritası | `GET /api/body-map/getProgramMap?date=` | `BodyMapService.GetProgramMap` |
| Ders türünün etkileri | `GET getLessonEffects/{id}`, `PUT updateLessonEffects/{id}` | `LessonEffectService` |
| Yoklama | `PUT /api/sessions/updateAttendance/{id}/{memberId}` | `SessionMemberService.UpdateAttendance` |

**Nasıl hesaplanır?**

- Bölge puanı = üyenin **geldiği** derslerin o bölgeye verdiği yoğunlukların (1-3) toplamı. Toplama SQL'de `SUM ... GROUP BY` ile yapılır.
- Denge puanı = bölge puanlarının ortalaması / en yüksek bölge puanı × 100. Bütün bölgeler eşit çalışırsa 100 olur.
- Öneri puanı = (en yüksek bölge puanı − bölgenin puanı + 1) × dersin yoğunluğu. Hedef bölgede iki katıdır; ders için bölgeler toplanır.
- Dikkat bölgesini yoğun (3) çalıştıran ders önerilmez, hafif veya orta olan uyarıyla gösterilir. Tıbbi tavsiye değildir.

Tablolar: `kas_bolgeleri`, `ders_etkileri`, `uye_bolgeleri` ve `oturum_katilimcilari.attended` sütunu.

## Kurallar ve kararlar

- **Başlamamış oturuma yoklama girilemez (409).** Harita yalnızca gerçekleşmiş dersleri sayar.

- **Silme kimlikle yapılır.** Aynı adlı iki üyeden yalnızca seçilen silinir.
- **Bağlı kayıt varsa silme engellenir (409).** Oturumu olan salon ve eğitmen, kullanılan ders türü ve aidat kaydı olan üye silinemez. Kontrol serviste yapılır; veritabanındaki FOREIGN KEY ikinci güvencedir.
- **Katılımcı kaydı ayrı tablodadır** (`oturum_katilimcilari`). Silinince üye ve oturum korunur.
- **Tahsilat ödeme gününe göre hesaplanır.** Aidatın ait olduğu aya göre değil, `paid_date` alanına göre. Bekleyen aidat ayrı gösterilir ve bütün dönemleri kapsar.
- **Rapor performansı:** üç toplam tek SQL sorgusunda `SUM ... FILTER` ile hesaplanır, `paid_date` sütununda index vardır.

| HTTP kodu | Anlamı |
|---|---|
| 200 / 201 / 204 | Başarılı / kayıt oluştu / silindi |
| 400 | Geçersiz giriş (ör. boş ad) |
| 404 | Kayıt yok |
| 409 | Kayıt başka bir kayda bağlı veya zaten var |
| 503 | Veritabanına ulaşılamıyor |

## Yapay zekâ kullanımı

Geliştirmede yapay zekâ (Claude) desteği alındı.
