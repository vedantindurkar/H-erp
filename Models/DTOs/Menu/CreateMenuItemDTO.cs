using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Menu
{
    public class CreateMenuItemDTO
    {
        [Required]
        public int HotelId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(200)]
        public string ItemName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required]
        public string ItemType { get; set; }

        public string ImageUrl { get; set; }

        public int PreparationTime { get; set; }
    }
}
