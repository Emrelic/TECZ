# Muhasebe Bilanço Yönetim Sistemi - Prompt Günlüğü

## Proje Başlangıç Tarihi: 2025-11-17

### İlk Gereksinimler:
1. Masaüstü programı (eczane için)
2. Ana bilgisayar ve terminal yapısı (aynı ağ üzerinde)
3. T cetveli formatında bilanço görünümü
4. TMS (Türkiye Muhasebe Standartları) uyumlu
5. Kullanıcı yetkilendirme sistemi
6. Ayarlanabilir bilanço maddeleri görünürlüğü

### Teknoloji Kararları:
- **Platform**: Sadece Windows masaüstü
- **Teknoloji**: C# WPF (.NET 6/8)
- **Veritabanı**: PostgreSQL (ağ üzerinde paylaşımlı)
- **Standart**: TMS (Türkiye Muhasebe Standartları)

### Neden WPF Seçildi:
- Düşük RAM kullanımı (20-30MB)
- Native Windows performansı
- Eczane donanımları ile kolay entegrasyon
- Entity Framework ile PostgreSQL desteği
- Hızlı başlangıç süresi

### Proje Modülleri:
1. Login/Authentication sistemi
2. T cetveli ana sayfa
3. Bilanço maddeleri yönetimi
4. Kullanıcı yönetimi
5. Ayarlar modülü
6. Yetkilendirme sistemi

### Özellikler:
- Şifreli/şifresiz erişim ayarları
- Kullanıcı bazlı madde görünürlüğü
- Tıklanabilir bilanço maddeleri
- Veri giriş formları