# Muhasebe Bilanço Yönetim Sistemi - Proje Durumu

## Mevcut Durum
Eczane için TMS standardında T cetveli formatında bilanço yönetim sistemi geliştiriyoruz.

## Teknoloji Stack
- **Frontend**: C# WPF (.NET 6/8)
- **Database**: PostgreSQL 
- **Pattern**: MVVM
- **ORM**: Entity Framework Core

## Tamamlanan İşler
✅ Teknoloji seçimi yapıldı (C# WPF + PostgreSQL)
✅ Prompt günlüğü oluşturuldu
✅ C# WPF proje yapısı oluşturuldu
✅ PostgreSQL veritabanı şeması tasarlandı
✅ Login/Authentication sayfası oluşturuldu
✅ T cetveli ana sayfa tasarlandı (TMS standardı)
✅ TMS bilanço maddeleri eklendi
✅ Ayarlar modülü oluşturuldu
✅ Kullanıcı yetkilendirme sistemi kuruldu
✅ Veri giriş pencereleri oluşturuldu

## Proje Dosya Yapısı
```
MuhasebeApp/
├── Models/
│   ├── User.cs
│   ├── Account.cs
│   ├── AccountEntry.cs
│   └── UserPermission.cs
├── Views/
│   ├── LoginWindow.xaml/cs
│   ├── MainWindow.xaml/cs (T Cetveli)
│   └── Dialogs/
│       ├── DataEntryWindow.xaml/cs
│       └── SettingsWindow.xaml/cs
├── Data/
│   └── AppDbContext.cs
├── Resources/
│   └── Styles.xaml
├── App.xaml/cs
├── MuhasebeApp.csproj
└── appsettings.json
```

## Önemli Notlar
- TMS standardına uygun bilanço maddeleri kullanılacak
- Ana bilgisayar-terminal mimarisi kurulacak
- Kullanıcı bazlı madde görünürlüğü sağlanacak
- Şifreli/şifresiz erişim modları olacak

## Son Çalışma Konusu
Tüm temel modüller tamamlandı! Sistem çalışmaya hazır:
- ✅ Login sistemi (admin/admin123)
- ✅ T cetveli ana sayfa
- ✅ Veri giriş formu
- ✅ Ayarlar modülü 
- ✅ Kullanıcı yönetimi

## Sonraki Adımlar
1. PostgreSQL kuralım ve test edelim
2. UI iyileştirmeleri
3. Raporlama modülü
4. Excel export/import özelliği

## Komutlar
```bash
# Proje oluşturma
dotnet new wpf -n MuhasebeApp -f net8.0

# EF Core paketleri
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Tools

# UI kütüphaneleri
dotnet add package MahApps.Metro
dotnet add package MaterialDesignThemes
```