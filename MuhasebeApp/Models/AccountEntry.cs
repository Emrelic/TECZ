using System;
using System.ComponentModel.DataAnnotations;

namespace MuhasebeApp.Models
{
    public class AccountEntry
    {
        public int Id { get; set; }
        
        public int AccountId { get; set; }
        public virtual Account Account { get; set; }
        
        public DateTime EntryDate { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; }
        
        public decimal DebitAmount { get; set; }  // Borç
        public decimal CreditAmount { get; set; } // Alacak
        
        [MaxLength(50)]
        public string DocumentNumber { get; set; }
        
        public EntryType Type { get; set; }
        
        public int CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        
        public int? PeriodYear { get; set; }
        public int? PeriodMonth { get; set; }
        
        public bool IsDeleted { get; set; }
    }
    
    public enum EntryType
    {
        Opening,        // Açılış
        Normal,         // Normal
        Closing,        // Kapanış
        Adjustment,     // Düzeltme
        Transfer        // Virman
    }
}