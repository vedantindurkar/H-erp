using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Notification;


namespace HotelERP.Services.Interfaces
{
    public interface INotificationService
    {
        Task<bool> CreateNotificationAsync(CreateNotificationDTO dto);
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(
            int userId,
            bool unreadOnly = false
        );
        Task<bool> MarkAsReadAsync(int notificationId);
        Task<int> GetUnreadCountAsync(int userId);
    }
}
