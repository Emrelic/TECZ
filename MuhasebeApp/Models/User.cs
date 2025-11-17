using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MuhasebeApp.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }
        
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsGuest { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        
        // Navigation properties
        public virtual ICollection<UserPermission> Permissions { get; set; }
        public virtual ICollection<AccountEntry> AccountEntries { get; set; }
    }
}