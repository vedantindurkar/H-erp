using System.Security.Cryptography;
using System.Text;
using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Repositories;
using HotelERP.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HotelERP.Repositories.Interfaces;
using HotelERP.Repositories.Implementations;

using HotelERP.Models.DTOs.Auth;


namespace HotelERP.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool Success, string Message, User User)> LoginAsync(
            string username,
            string password)
        {
            var user = await _unitOfWork.Users.Query()
                .Include(u => u.Role)
                .Include(u => u.Hotel)
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user == null)
                return (false, "Invalid username or password", null);

            if (!VerifyPassword(password, user.PasswordHash))
                return (false, "Invalid username or password", null);

            user.LastLoginDate = DateTime.Now;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            return (true, "Login successful", user);
        }

        public async Task<(bool Success, string Message)> RegisterAsync(RegisterDTO dto)
        {
            if (await _unitOfWork.Users.AnyAsync(u => u.Username == dto.Username))
                return (false, "Username already exists");

            if (await _unitOfWork.Users.AnyAsync(u => u.Email == dto.Email))
                return (false, "Email already exists");

            var role = await _unitOfWork.Roles.GetFirstOrDefaultAsync(r => r.RoleName == "user");

            if (role == null)
                return (false, "please provide a role");

            try
            {
                var user = new User
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Username = dto.Username,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    PasswordHash = HashPassword(dto.Password),
                    IsActive = true,
                    RoleId = role.RoleId,
                    CreatedDate = DateTime.Now
                };

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveAsync();

                var customer = new Customer
                {
                    UserId = user.UserId,
                    Address = dto.Address,
                    City = dto.City,
                    State = dto.State,
                    Country = dto.Country,
                    ZipCode = dto.ZipCode
                };

                await _unitOfWork.Customers.AddAsync(customer);
                await _unitOfWork.SaveAsync();

                _unitOfWork.Commit();
                return (true, "Registration successful");
            }
            catch
            {
                _unitOfWork.Rollback();
                return (false, "Registration failed");
            }

        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(
            int userId,
            string oldPassword,
            string newPassword)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                return (false, "User not found");

            if (!VerifyPassword(oldPassword, user.PasswordHash))
                return (false, "Current password is incorrect");

            user.PasswordHash = HashPassword(newPassword);
            user.ModifiedDate = DateTime.Now;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();

            return (true, "Password changed successfully");
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}
