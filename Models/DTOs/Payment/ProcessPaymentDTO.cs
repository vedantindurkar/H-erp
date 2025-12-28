using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Payment
{
    public class ProcessPaymentDTO
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string TransactionId { get; set; }
    }
}
