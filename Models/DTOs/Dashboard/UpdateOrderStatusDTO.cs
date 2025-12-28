using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Dashboard
{
    public class UpdateOrderStatusDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
