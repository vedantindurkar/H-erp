using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Auth;


namespace HotelERP.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, User User)> LoginAsync(string username, string password);
        Task<(bool Success, string Message)> RegisterAsync(RegisterDTO dto);
        Task<(bool Success, string Message)> ChangePasswordAsync(
            int userId,
            string oldPassword,
            string newPassword
        );

        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
