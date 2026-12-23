-- Tablo adlarını Türkçe yapar. En son, bir kez çalıştırın.
-- Kayıtlar, ilişkiler, izinler ve güvenlik kuralları aynen korunur.
BEGIN;
ALTER TABLE studio.members RENAME TO uyeler;
ALTER TABLE studio.rooms RENAME TO salonlar;
ALTER TABLE studio.trainers RENAME TO egitmenler;
ALTER TABLE studio.lesson_types RENAME TO ders_turleri;
ALTER TABLE studio.sessions RENAME TO oturumlar;
ALTER TABLE studio.session_members RENAME TO oturum_katilimcilari;
ALTER TABLE studio.enrollments RENAME TO ders_kayitlari;
ALTER TABLE studio.membership_dues RENAME TO aidatlar;
ALTER TABLE studio.body_regions RENAME TO kas_bolgeleri;
ALTER TABLE studio.lesson_effects RENAME TO ders_etkileri;
ALTER TABLE studio.member_regions RENAME TO uye_bolgeleri;
COMMIT;
