-- Vücut Haritası dolu görünsün diye örnek kayıtlar. 04'ten sonra bir kez çalıştırın.
-- Yalnızca kurgusal veri. Tarihler çalıştırıldığı güne göre yerleşir.
BEGIN;
-- 'Örnek Üye 01' gibi adlar yerine kurgusal adlar. Sizin değiştirdiğiniz adlara dokunmaz.
UPDATE studio.members m SET name = n.name
FROM (VALUES (1, 'Elif Aksoy'), (2, 'Mert Tunalı'), (3, 'Selin Koçer'), (4, 'Burak Ersan'), (5, 'Derya Ulu'), (6, 'Kerem Alkan'),
    (7, 'Naz Bilgin'), (8, 'Onur Sezer'), (9, 'İpek Duru'), (10, 'Tolga Mutlu'), (11, 'Ceren Yücel'), (12, 'Arda Güneş')) AS n(id, name)
WHERE m.id = n.id AND m.name LIKE 'Örnek Üye %';

INSERT INTO studio.lesson_types (name) VALUES ('Barre'), ('Esneme'), ('Fonksiyonel');

INSERT INTO studio.lesson_effects (lesson_type_id, region_id, intensity)
SELECT l.id, r.id, e.intensity
FROM (VALUES
    ('Reformer', 'core', 3), ('Reformer', 'glutes', 2), ('Reformer', 'quads', 2), ('Reformer', 'arms', 1),
    ('Mat Pilates', 'core', 3), ('Mat Pilates', 'lower_back', 2), ('Mat Pilates', 'glutes', 1),
    ('Yoga', 'upper_back', 2), ('Yoga', 'shoulders', 2), ('Yoga', 'hamstrings', 2), ('Yoga', 'lower_back', 1),
    ('Barre', 'calves', 3), ('Barre', 'quads', 3), ('Barre', 'glutes', 2),
    ('Esneme', 'hamstrings', 2), ('Esneme', 'lower_back', 2), ('Esneme', 'calves', 1), ('Esneme', 'shoulders', 1),
    ('Fonksiyonel', 'chest', 3), ('Fonksiyonel', 'arms', 3), ('Fonksiyonel', 'shoulders', 2), ('Fonksiyonel', 'upper_back', 2)
) AS e(lesson, code, intensity)
JOIN studio.lesson_types l ON l.name = e.lesson
JOIN studio.body_regions r ON r.code = e.code;

-- Son 56 gün ve önümüzdeki 12 gün için her gün bir oturum; ders türleri sırayla döner.
INSERT INTO studio.sessions (session_date, start_time, lesson_type_id, room_id, trainer_id)
SELECT (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date + d, '19:30',
    (SELECT id FROM studio.lesson_types ORDER BY id OFFSET (d + 56) % 6 LIMIT 1),
    (d + 56) % 3 + 1, (d + 56) % 4 + 1
FROM generate_series(-56, 12) AS d WHERE d <> 0;

-- Üyeler farklı derslere gider; bu yüzden haritaları da farklı görünür.
INSERT INTO studio.session_members (session_id, member_id, attended)
SELECT s.id, m.id, true
FROM studio.sessions s CROSS JOIN studio.members m
WHERE s.session_date < (CURRENT_TIMESTAMP AT TIME ZONE 'Europe/Istanbul')::date
  AND m.id <= 12 AND (s.lesson_type_id * m.id + s.id) % 5 < 2
ON CONFLICT DO NOTHING;

INSERT INTO studio.member_regions (member_id, region_id, kind) VALUES
    (1, 5, 'focus'), (1, 10, 'care'), (2, 7, 'focus'), (3, 6, 'care') ON CONFLICT DO NOTHING;
COMMIT;
