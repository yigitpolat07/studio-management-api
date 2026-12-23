-- Vücut Haritası özelliğinin tabloları. 03_ekler.sql'den SONRA bir kez çalıştırın.
BEGIN;

-- 1) Haritadaki kas bölgeleri. code, React'teki insan figürünün parçasıyla aynıdır.
CREATE TABLE studio.body_regions (
    id integer PRIMARY KEY,
    code text NOT NULL UNIQUE,
    name text NOT NULL
);
INSERT INTO studio.body_regions (id, code, name) VALUES
    (1, 'shoulders', 'Omuz'), (2, 'chest', 'Göğüs'), (3, 'arms', 'Kol'), (4, 'core', 'Karın'),
    (5, 'upper_back', 'Sırt'), (6, 'lower_back', 'Bel'), (7, 'glutes', 'Kalça'),
    (8, 'quads', 'Ön bacak'), (9, 'hamstrings', 'Arka bacak'), (10, 'calves', 'Baldır');

-- 2) Ders türü hangi bölgeyi ne kadar çalıştırır? 1 hafif, 2 orta, 3 yoğun.
CREATE TABLE studio.lesson_effects (
    lesson_type_id integer NOT NULL REFERENCES studio.lesson_types(id) ON DELETE CASCADE,
    region_id integer NOT NULL REFERENCES studio.body_regions(id),
    intensity integer NOT NULL CHECK (intensity BETWEEN 1 AND 3),
    PRIMARY KEY (lesson_type_id, region_id)
);

-- 3) Üyenin geliştirmek istediği (focus) ve dikkat edilmesini istediği (care) bölgeler.
CREATE TABLE studio.member_regions (
    member_id integer NOT NULL REFERENCES studio.members(id) ON DELETE CASCADE,
    region_id integer NOT NULL REFERENCES studio.body_regions(id),
    kind text NOT NULL CHECK (kind IN ('focus', 'care')),
    PRIMARY KEY (member_id, region_id)
);

-- 4) Yoklama: harita yalnızca üyenin gerçekten geldiği oturumları sayar.
ALTER TABLE studio.session_members ADD COLUMN attended boolean NOT NULL DEFAULT false;

-- 5) Güvenlik: diğer tablolarla aynı kurallar.
GRANT SELECT ON studio.body_regions TO studio_backend;
GRANT SELECT, INSERT, DELETE ON studio.lesson_effects, studio.member_regions TO studio_backend;
GRANT UPDATE (attended) ON studio.session_members TO studio_backend;
DO $$
DECLARE table_name text; api_role text;
BEGIN
    FOREACH table_name IN ARRAY ARRAY['body_regions','lesson_effects','member_regions'] LOOP
        EXECUTE format('ALTER TABLE studio.%I ENABLE ROW LEVEL SECURITY', table_name);
        EXECUTE format('ALTER TABLE studio.%I FORCE ROW LEVEL SECURITY', table_name);
        EXECUTE format('CREATE POLICY backend_access ON studio.%I FOR ALL TO studio_backend USING (true) WITH CHECK (true)', table_name);
        EXECUTE format('REVOKE ALL ON studio.%I FROM PUBLIC', table_name);
        FOREACH api_role IN ARRAY ARRAY['anon','authenticated','service_role'] LOOP
            IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = api_role) THEN
                EXECUTE format('REVOKE ALL ON studio.%I FROM %I', table_name, api_role);
            END IF;
        END LOOP;
    END LOOP;
END $$;
COMMIT;
