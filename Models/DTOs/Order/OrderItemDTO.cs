using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Order
{
    public class OrderItemDTO
    {
        [Required]
        public int MenuItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        public string SpecialRequest { get; set; }
    }
}
