using Microsoft.EntityFrameworkCore;
using MuhasebeApp.Models;
using System.Linq;

namespace MuhasebeApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AccountEntry> AccountEntries { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            });

            // Account entity configuration
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                
                entity.HasOne(e => e.ParentAccount)
                      .WithMany(e => e.SubAccounts)
                      .HasForeignKey(e => e.ParentAccountId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // AccountEntry entity configuration
            modelBuilder.Entity<AccountEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DebitAmount).HasPrecision(18, 2);
                entity.Property(e => e.CreditAmount).HasPrecision(18, 2);
                
                entity.HasOne(e => e.Account)
                      .WithMany(e => e.Entries)
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.CreatedByUser)
                      .WithMany(e => e.AccountEntries)
                      .HasForeignKey(e => e.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // UserPermission entity configuration
            modelBuilder.Entity<UserPermission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.AccountId }).IsUnique();
                
                entity.HasOne(e => e.User)
                      .WithMany(e => e.Permissions)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Account)
                      .WithMany(e => e.Permissions)
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data for TMS accounts
            SeedAccounts(modelBuilder);
        }

        private void SeedAccounts(ModelBuilder modelBuilder)
        {
            // TMS standardına göre ana hesaplar - tümü için Description eklendi
            modelBuilder.Entity<Account>().HasData(
                // DÖNEN VARLIKLAR
                new Account { Id = 10, Code = "10", Name = "HAZIR DEĞERLER", Description = "Nakit ve benzeri likit varlıklar", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 11, Code = "11", Name = "MENKUL KIYMETLER", Description = "Kısa vadeli yatırımlar", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 12, Code = "12", Name = "TİCARİ ALACAKLAR", Description = "Müşteri alacakları", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 13, Code = "13", Name = "DİĞER ALACAKLAR", Description = "Diğer alacaklar", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 15, Code = "15", Name = "STOKLAR", Description = "Mal ve malzeme stokları", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 17, Code = "17", Name = "YILLARA YAYGIN İNŞAAT VE ONARIM MALİYETLERİ", Description = "Yapım işleri", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 18, Code = "18", Name = "GELECEK AYLARA AİT GİDERLER VE GELİR TAHAKKUKLARI", Description = "Gelecek ay giderleri", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                new Account { Id = 19, Code = "19", Name = "DİĞER DÖNEN VARLIKLAR", Description = "Diğer kısa vadeli varlıklar", Type = AccountType.Asset, Category = AccountCategory.CurrentAssets },
                
                // DURAN VARLIKLAR
                new Account { Id = 22, Code = "22", Name = "TİCARİ ALACAKLAR", Description = "Uzun vadeli müşteri alacakları", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 23, Code = "23", Name = "DİĞER ALACAKLAR", Description = "Uzun vadeli diğer alacaklar", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 24, Code = "24", Name = "MALİ DURAN VARLIKLAR", Description = "Uzun vadeli yatırımlar", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 25, Code = "25", Name = "MADDİ DURAN VARLIKLAR", Description = "Arazi, bina, makine ve teçhizat", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 26, Code = "26", Name = "MADDİ OLMAYAN DURAN VARLIKLAR", Description = "Patent, lisans, yazılım", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 27, Code = "27", Name = "ÖZEL TÜKENMEYE TABİ VARLIKLAR", Description = "Maden hakları ve rezervler", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 28, Code = "28", Name = "GELECEK YILLARA AİT GİDERLER VE GELİR TAHAKKUKLARI", Description = "Gelecek yıl giderleri", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                new Account { Id = 29, Code = "29", Name = "DİĞER DURAN VARLIKLAR", Description = "Diğer uzun vadeli varlıklar", Type = AccountType.Asset, Category = AccountCategory.FixedAssets },
                
                // KISA VADELİ YABANCI KAYNAKLAR
                new Account { Id = 30, Code = "30", Name = "MALİ BORÇLAR", Description = "Kısa vadeli krediler", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 32, Code = "32", Name = "TİCARİ BORÇLAR", Description = "Tedarikçi borçları", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 33, Code = "33", Name = "DİĞER BORÇLAR", Description = "Diğer borçlar", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 34, Code = "34", Name = "ALINAN AVANSLAR", Description = "Müşterilerden alınan avanslar", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 35, Code = "35", Name = "YILLARA YAYGIN İNŞAAT VE ONARIM HAKEDİŞLERİ", Description = "Yapım hakediş bedelleri", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 36, Code = "36", Name = "ÖDENECEK VERGİ VE DİĞER YÜKÜMLÜLÜKLER", Description = "Vergi borçları", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 37, Code = "37", Name = "BORÇ VE GİDER KARŞILIKLARI", Description = "Ayrılan karşılıklar", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 38, Code = "38", Name = "GELECEK AYLARA AİT GELİRLER VE GİDER TAHAKKUKLARI", Description = "Gelecek ay gelirleri", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                new Account { Id = 39, Code = "39", Name = "DİĞER KISA VADELİ YABANCI KAYNAKLAR", Description = "Diğer kısa vadeli borçlar", Type = AccountType.Liability, Category = AccountCategory.ShortTermLiabilities },
                
                // UZUN VADELİ YABANCI KAYNAKLAR
                new Account { Id = 40, Code = "40", Name = "MALİ BORÇLAR", Description = "Uzun vadeli krediler", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                new Account { Id = 42, Code = "42", Name = "TİCARİ BORÇLAR", Description = "Uzun vadeli tedarikçi borçları", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                new Account { Id = 43, Code = "43", Name = "DİĞER BORÇLAR", Description = "Uzun vadeli diğer borçlar", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                new Account { Id = 44, Code = "44", Name = "ALINAN AVANSLAR", Description = "Uzun vadeli alınan avanslar", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                new Account { Id = 47, Code = "47", Name = "BORÇ VE GİDER KARŞILIKLARI", Description = "Uzun vadeli karşılıklar", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                new Account { Id = 48, Code = "48", Name = "GELECEK YILLARA AİT GELİRLER VE GİDER TAHAKKUKLARI", Description = "Gelecek yıl gelirleri", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                new Account { Id = 49, Code = "49", Name = "DİĞER UZUN VADELİ YABANCI KAYNAKLAR", Description = "Diğer uzun vadeli kaynaklar", Type = AccountType.Liability, Category = AccountCategory.LongTermLiabilities },
                
                // ÖZKAYNAKLAR
                new Account { Id = 50, Code = "50", Name = "ÖDENMİŞ SERMAYE", Description = "Şirket sermayesi", Type = AccountType.Equity, Category = AccountCategory.ShareholdersEquity },
                new Account { Id = 52, Code = "52", Name = "SERMAYE YEDEKLERİ", Description = "Sermaye primi ve benzeri yedekler", Type = AccountType.Equity, Category = AccountCategory.ShareholdersEquity },
                new Account { Id = 54, Code = "54", Name = "KAR YEDEKLERİ", Description = "Yasal yedekler ve kar yedekleri", Type = AccountType.Equity, Category = AccountCategory.ShareholdersEquity },
                new Account { Id = 57, Code = "57", Name = "GEÇMİŞ YILLAR KARLARI", Description = "Birikmiş karlar", Type = AccountType.Equity, Category = AccountCategory.ShareholdersEquity },
                new Account { Id = 58, Code = "58", Name = "GEÇMİŞ YILLAR ZARARLARI (-)", Description = "Birikmiş zararlar", Type = AccountType.Equity, Category = AccountCategory.ShareholdersEquity },
                new Account { Id = 59, Code = "59", Name = "DÖNEM NET KARI (ZARARI)", Description = "Cari dönem kar/zarar", Type = AccountType.Equity, Category = AccountCategory.ShareholdersEquity }
            );
        }
    }
}