using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MuhasebeApp.Models
{
    public class Account
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string Code { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; }
        
        public AccountType Type { get; set; }
        public AccountCategory Category { get; set; }
        
        public bool IsActive { get; set; } = true;
        public bool IsVisible { get; set; } = true;
        public bool RequiresAuthentication { get; set; } = false;
        
        public int? ParentAccountId { get; set; }
        public virtual Account ParentAccount { get; set; }
        
        // Navigation properties
        public virtual ICollection<Account> SubAccounts { get; set; }
        public virtual ICollection<AccountEntry> Entries { get; set; }
        public virtual ICollection<UserPermission> Permissions { get; set; }
    }
    
    public enum AccountType
    {
        Asset,      // Aktif (Varlık)
        Liability,  // Pasif (Kaynak)
        Equity,     // Özkaynak
        Revenue,    // Gelir
        Expense     // Gider
    }
    
    public enum AccountCategory
    {
        // Aktif Kategorileri
        CurrentAssets,      // Dönen Varlıklar
        FixedAssets,        // Duran Varlıklar
        
        // Pasif Kategorileri
        ShortTermLiabilities,   // Kısa Vadeli Yabancı Kaynaklar
        LongTermLiabilities,    // Uzun Vadeli Yabancı Kaynaklar
        ShareholdersEquity      // Özkaynaklar
    }
}