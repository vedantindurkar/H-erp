using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Room
{
    public class CreateRoomDTO
    {
        [Required]
        public int HotelId { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; }

        [Required]
        public string RoomType { get; set; }

        public int? Floor { get; set; }

        [Required]
        [Range(1, 10)]
        public int Capacity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal PricePerNight { get; set; }

        public string Description { get; set; }
    }
}
