-- Pilates stüdyosunu fitness salonuna çevirir. 07'den sonra bir kez çalıştırın.
-- Yalnızca örnek adları değiştirir; sizin değiştirdiğiniz adlara, üyelere ve oturumlara dokunmaz.
BEGIN;
UPDATE studio.salonlar SET name = 'Ağırlık Salonu' WHERE id = 1 AND name = 'Salon 1';
UPDATE studio.salonlar SET name = 'Fonksiyonel Alan' WHERE id = 2 AND name = 'Salon 2';
UPDATE studio.salonlar SET name = 'Grup Dersi Salonu' WHERE id = 3 AND name = 'Salon 3';

UPDATE studio.ders_turleri SET name = 'Full Body' WHERE name = 'Reformer';
UPDATE studio.ders_turleri SET name = 'Karın ve Core' WHERE name = 'Mat Pilates';
UPDATE studio.ders_turleri SET name = 'Sırt ve Omuz' WHERE name = 'Yoga';
UPDATE studio.ders_turleri SET name = 'Bacak ve Kalça' WHERE name = 'Barre';
UPDATE studio.ders_turleri SET name = 'Esneme ve Mobilite' WHERE name = 'Esneme';
UPDATE studio.ders_turleri SET name = 'Göğüs ve Kol' WHERE name = 'Fonksiyonel';

-- Yeni derslerin çalıştırdığı kaslar: 1 hafif, 2 orta, 3 yoğun.
DELETE FROM studio.ders_etkileri WHERE lesson_type_id IN (
    SELECT id FROM studio.ders_turleri WHERE name IN
        ('Full Body', 'Karın ve Core', 'Sırt ve Omuz', 'Bacak ve Kalça', 'Esneme ve Mobilite', 'Göğüs ve Kol'));
INSERT INTO studio.ders_etkileri (lesson_type_id, region_id, intensity)
SELECT d.id, k.id, e.yogunluk
FROM (VALUES
    ('Full Body', 'Göğüs', 2), ('Full Body', 'Sırt', 2), ('Full Body', 'Karın', 2), ('Full Body', 'Ön bacak', 2),
    ('Full Body', 'Kalça', 1), ('Full Body', 'Kol', 1),
    ('Karın ve Core', 'Karın', 3), ('Karın ve Core', 'Bel', 2), ('Karın ve Core', 'Kalça', 1),
    ('Sırt ve Omuz', 'Sırt', 3), ('Sırt ve Omuz', 'Omuz', 3), ('Sırt ve Omuz', 'Kol', 1), ('Sırt ve Omuz', 'Bel', 1),
    ('Bacak ve Kalça', 'Ön bacak', 3), ('Bacak ve Kalça', 'Kalça', 3), ('Bacak ve Kalça', 'Arka bacak', 2), ('Bacak ve Kalça', 'Baldır', 2),
    ('Esneme ve Mobilite', 'Arka bacak', 2), ('Esneme ve Mobilite', 'Bel', 2), ('Esneme ve Mobilite', 'Omuz', 1), ('Esneme ve Mobilite', 'Baldır', 1),
    ('Göğüs ve Kol', 'Göğüs', 3), ('Göğüs ve Kol', 'Kol', 3), ('Göğüs ve Kol', 'Omuz', 1)
) AS e(ders, kas, yogunluk)
JOIN studio.ders_turleri d ON d.name = e.ders
JOIN studio.kas_bolgeleri k ON k.name = e.kas;

COMMENT ON TABLE studio.ders_turleri IS 'Ders türleri (Full Body, Sırt ve Omuz...)';
COMMIT;
