using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Repositories.Interfaces;
using HotelERP.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HotelERP.Models.DTOs.Payment;

namespace HotelERP.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool Success, string Message, Payment? Payment)> ProcessPaymentAsync(ProcessPaymentDTO dto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);
            if (order == null)
                return (false, "Order not found", null);

            var payment = new Payment
            {
                OrderId = dto.OrderId,
                PaymentMethod = dto.PaymentMethod,
                Amount = dto.Amount,
                TransactionId = dto.TransactionId ?? Guid.NewGuid().ToString(),
                PaymentStatus = "Completed",
                PaymentDate = DateTime.Now,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Payments.AddAsync(payment);
            await _unitOfWork.SaveAsync();

            return (true, "Payment processed successfully", payment);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByOrderAsync(int orderId)
        {
            return await _unitOfWork.Payments.FindAsync(p => p.OrderId == orderId);
        }

        public async Task<Payment?> GetPaymentByIdAsync(int paymentId)
        {
            return await _unitOfWork.Payments.Query()
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
        }
    }
}
