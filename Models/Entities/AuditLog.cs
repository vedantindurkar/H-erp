using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelERP.Models.Entities
{
    public class AuditLog
    {
        [Key]
        public int AuditId { get; set; }

        public int? UserId { get; set; }

        [Required, MaxLength(100)]
        public string Action { get; set; }

        [MaxLength(100)]
        public string TableName { get; set; }

        public int? RecordId { get; set; }

        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        [MaxLength(50)]
        public string IpAddress { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}