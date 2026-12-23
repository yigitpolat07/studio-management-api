-- Projeye eklenen özellikler için veritabanı değişiklikleri.
-- 01_schema.sql ve 02_seed.sql'den SONRA, Supabase SQL Editor'da bir kez çalıştırın.
BEGIN;

-- 1) Hangi üyenin hangi oturuma katılacağını tutar.
--    Üye veya oturum silinirse yalnızca aradaki kayıt da silinir (CASCADE).
CREATE TABLE studio.session_members (
    session_id integer NOT NULL REFERENCES studio.sessions(id) ON DELETE CASCADE,
    member_id integer NOT NULL REFERENCES studio.members(id) ON DELETE CASCADE,
    PRIMARY KEY (session_id, member_id)
);
CREATE INDEX session_members_member_idx ON studio.session_members(member_id);
ALTER TABLE studio.session_members ENABLE ROW LEVEL SECURITY;
ALTER TABLE studio.session_members FORCE ROW LEVEL SECURITY;
CREATE POLICY backend_access ON studio.session_members FOR ALL TO studio_backend USING (true) WITH CHECK (true);

-- 2) Üye silinince ders türü kayıtları da silinsin.
ALTER TABLE studio.enrollments DROP CONSTRAINT enrollments_member_id_fkey;
ALTER TABLE studio.enrollments ADD CONSTRAINT enrollments_member_id_fkey
    FOREIGN KEY (member_id) REFERENCES studio.members(id) ON DELETE CASCADE;

-- 3) Haftalık/aylık tahsilat için paranın alındığı gün gerekir.
--    Eski ödenmiş kayıtların günü bilinmediği için bu dosyanın çalıştığı gün yazılır.
ALTER TABLE studio.membership_dues ADD COLUMN paid_date date;
UPDATE studio.membership_dues
    SET paid_date = (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date WHERE is_paid;
ALTER TABLE studio.membership_dues ADD CONSTRAINT paid_date_check CHECK (is_paid = (paid_date IS NOT NULL));
-- Rapor sorgusu tarihe göre arama yaptığı için index kullanılır.
CREATE INDEX membership_dues_paid_date_idx ON studio.membership_dues(paid_date);

-- 4) Backend rolüne yalnızca yeni işlemlerin gerektirdiği izinler verilir.
GRANT INSERT, DELETE ON studio.rooms, studio.trainers, studio.lesson_types TO studio_backend;
GRANT UPDATE (name) ON studio.rooms, studio.trainers, studio.lesson_types TO studio_backend;
GRANT DELETE ON studio.sessions, studio.members, studio.membership_dues TO studio_backend;
GRANT SELECT, INSERT, DELETE ON studio.session_members TO studio_backend;
GRANT USAGE, SELECT ON SEQUENCE studio.rooms_id_seq, studio.trainers_id_seq, studio.lesson_types_id_seq TO studio_backend;

-- 5) Yeni tabloyu Supabase Data API rollerine kapat.
REVOKE ALL ON studio.session_members FROM PUBLIC;
DO $$
DECLARE api_role text;
BEGIN
    FOREACH api_role IN ARRAY ARRAY['anon','authenticated','service_role'] LOOP
        IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = api_role) THEN
            EXECUTE format('REVOKE ALL ON studio.session_members FROM %I', api_role);
        END IF;
    END LOOP;
END $$;
COMMIT;
