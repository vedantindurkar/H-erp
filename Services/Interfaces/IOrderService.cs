using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Order;

namespace HotelERP.Services.Interfaces
{
    public interface IOrderService
    {
        Task<(bool Success, string Message, Order Order)> CreateOrderAsync(CreateOrderDTO dto);
        Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string status);
        Task<(bool Success, string Message)> CancelOrderAsync(int orderId, string reason);

        Task<Order> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetOrdersByCustomerAsync(int customerId);
        Task<IEnumerable<Order>> GetOrdersByHotelAsync(int hotelId, string status = null);

        Task<(bool Success, string Message)> AddOrderItemAsync(int orderId, OrderItemDTO dto);
        Task<decimal> CalculateOrderTotalAsync(int orderId);
    }
}
