# 🏥 Eczane Muhasebe Bilanço Sistemi

Modern C# WPF tabanlı, TMS standardında T cetveli muhasebe yönetim sistemi.

## ✨ Özellikler

- 🔐 **Güvenli Giriş**: Admin ve misafir kullanıcı desteği
- 📊 **T Cetveli**: TMS standardında bilanço görünümü
- 📝 **Veri Girişi**: Borç/alacak işlemleri
- 👥 **Kullanıcı Yönetimi**: Rol tabanlı yetkilendirme
- ⚙️ **Ayarlar**: Hesap görünürlüğü ve izinler
- 🏢 **Çoklu Terminal**: Ağ üzerinde paylaşımlı kullanım

## 🛠️ Teknoloji Stack

- **Frontend**: WPF (.NET 8) + Material Design
- **Backend**: C# + Entity Framework Core
- **Database**: PostgreSQL
- **Pattern**: MVVM
- **Security**: BCrypt password hashing

## 📋 Gereksinimler

- Windows 10/11
- .NET 8 SDK
- PostgreSQL 12+
- 4GB RAM minimum

## ⚡ Hızlı Başlangıç

### 1. .NET 8 SDK Kurulum
```bash
winget install Microsoft.DotNet.SDK.8
```
Veya [buradan](https://dotnet.microsoft.com/download/dotnet/8.0) indirin.

### 2. PostgreSQL Kurulum
```bash
# PostgreSQL kur
winget install PostgreSQL.PostgreSQL

# Veritabanı oluştur
psql -U postgres -c "CREATE DATABASE \"MuhasebeDB\";"
```

### 3. Projeyi Çalıştır
```bash
# Proje dizinine git
cd MuhasebeApp

# Derle ve çalıştır
dotnet run
```

**VEYA** `RUN.bat` dosyasını çift tıklayın.

## 🔑 Varsayılan Giriş Bilgileri

- **Kullanıcı**: `admin`
- **Şifre**: `admin123`

## 📁 Proje Yapısı

```
MuhasebeApp/
├── Models/             # Veri modelleri
│   ├── User.cs
│   ├── Account.cs
│   └── AccountEntry.cs
├── Views/              # XAML sayfalar
│   ├── LoginWindow.xaml
│   ├── MainWindow.xaml
│   └── Dialogs/
├── Data/               # Entity Framework
│   └── AppDbContext.cs
├── Resources/          # Stil dosyaları
└── appsettings.json    # Ayarlar
```

## ⚙️ Veritabanı Ayarları

`appsettings.json` dosyasındaki bağlantı ayarlarını düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=MuhasebeDB;Username=postgres;Password=YourPassword"
  }
}
```

## 🎯 Ana Özellikler

### T Cetveli Bilanço
- TMS standardına uygun hesap planı
- Aktif/Pasif ayrımı
- Dönen/Duran varlıklar
- Kısa/Uzun vadeli borçlar
- Özkaynaklar

### Kullanıcı Yönetimi
- Admin kullanıcı yönetimi
- Hesap bazlı yetkilendirme
- Şifresiz misafir erişimi
- Oturum zaman aşımı

### Veri Girişi
- Borç/alacak kayıtları
- Belge takibi
- Gerçek zamanlı bakiye
- İşlem geçmişi

## 🔧 Gelecek Özellikler

- [ ] Excel import/export
- [ ] Raporlama modülü
- [ ] Backup/restore
- [ ] Grafik dashboard
- [ ] SMS/email bildirimleri

## 📞 Destek

Sorun bildirimi için GitHub Issues kullanın.

## 📄 Lisans

MIT License - Detaylar için LICENSE dosyasına bakın.

---

**© 2024 Eczane Muhasebe Sistemi v1.0**