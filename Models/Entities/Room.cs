using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelERP.Models.Entities
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        public int HotelId { get; set; }

        [Required, MaxLength(20)]
        public string RoomNumber { get; set; }

        [Required, MaxLength(50)]
        public string RoomType { get; set; }

        public int? Floor { get; set; }

        [Required]
        public int Capacity { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal PricePerNight { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Available";

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("HotelId")]
        public virtual Hotel Hotel { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<RoomBooking> RoomBookings { get; set; }
    }


}