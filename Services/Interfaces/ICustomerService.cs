using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;

namespace HotelERP.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<Customer?> GetCustomerByIdAsync(int customerId);
        Task<Customer?> GetCustomerByUserIdAsync(int userId);
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<(bool Success, string Message)> UpdateCustomerAsync(int customerId, Customer customer);
    }
}