using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Room
{
    public class RoomBookingDTO
    {
        [Required]
        public int RoomId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [Range(1, 10)]
        public int NumberOfGuests { get; set; }

        public string SpecialRequests { get; set; }
    }

}
