-- Tabloların ne tuttuğunu Supabase ekranında gösterir. Veriyi değiştirmez, tekrar çalıştırılabilir.
COMMENT ON TABLE studio.rooms IS 'Salonlar';
COMMENT ON TABLE studio.trainers IS 'Eğitmenler ve saatlik ücretleri';
COMMENT ON TABLE studio.lesson_types IS 'Ders türleri (Reformer, Yoga...)';
COMMENT ON TABLE studio.sessions IS 'Ders programı: hangi gün, saat, salon, eğitmen ve ders türü';
COMMENT ON TABLE studio.members IS 'Üyeler ve aylık aidat tutarları';
COMMENT ON TABLE studio.enrollments IS 'Üyenin kayıtlı olduğu ders türleri';
COMMENT ON TABLE studio.membership_dues IS 'Aylık aidatlar: tutar, ödendi mi, ne zaman ödendi';
COMMENT ON TABLE studio.session_members IS 'Oturumun katılımcıları ve yoklama (attended)';
COMMENT ON TABLE studio.body_regions IS 'Vücut haritasındaki 10 kas bölgesi';
COMMENT ON TABLE studio.lesson_effects IS 'Ders türünün hangi kası ne kadar çalıştırdığı (1-3)';
COMMENT ON TABLE studio.member_regions IS 'Üyenin hedef (focus) ve dikkat (care) bölgeleri';
