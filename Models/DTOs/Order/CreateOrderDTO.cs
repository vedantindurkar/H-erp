using HotelERP.Models.DTOs.Auth;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Order
{
    public class CreateOrderDTO
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int HotelId { get; set; }

        public int? RoomId { get; set; }

        [Required]
        public string OrderType { get; set; }

        public string SpecialInstructions { get; set; }

        public decimal DiscountAmount { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        [Required]
        public List<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();
    }
}
