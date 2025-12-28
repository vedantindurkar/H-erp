using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Order
{
    public class UpdateOrderStatusDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
