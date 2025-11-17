using System;
using System.ComponentModel.DataAnnotations;

namespace MuhasebeApp.Models
{
    public class UserPermission
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public virtual User User { get; set; }
        
        public int AccountId { get; set; }
        public virtual Account Account { get; set; }
        
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        
        public DateTime CreatedDate { get; set; }
    }
}