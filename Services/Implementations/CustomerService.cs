using HotelERP.Models.Entities;
using HotelERP.Repositories.Interfaces;
using HotelERP.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelERP.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            return await _unitOfWork.Customers.Query()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task<Customer?> GetCustomerByUserIdAsync(int userId)
        {
            return await _unitOfWork.Customers.Query()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _unitOfWork.Customers.Query()
                .Include(c => c.User)
                .Where(c => c.User.IsActive)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> UpdateCustomerAsync(int customerId, Customer customer)
        {
            var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (existingCustomer == null)
                return (false, "Customer not found");

            existingCustomer.Address = customer.Address;
            existingCustomer.City = customer.City;
            existingCustomer.State = customer.State;
            existingCustomer.Country = customer.Country;
            existingCustomer.ZipCode = customer.ZipCode;
            existingCustomer.PreferredPaymentMethod = customer.PreferredPaymentMethod;
            existingCustomer.ModifiedDate = DateTime.Now;

            _unitOfWork.Customers.Update(existingCustomer);
            await _unitOfWork.SaveAsync();

            return (true, "Customer updated successfully");
        }
    }
}