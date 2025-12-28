using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Payment;

namespace HotelERP.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<(bool Success, string Message, Payment? Payment)> ProcessPaymentAsync(ProcessPaymentDTO dto);
        Task<IEnumerable<Payment>> GetPaymentsByOrderAsync(int orderId);
        Task<Payment?> GetPaymentByIdAsync(int paymentId);
    }
}