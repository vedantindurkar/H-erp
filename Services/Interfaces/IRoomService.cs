using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Room;

namespace HotelERP.Services.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task<IEnumerable<Room>> GetRoomsByHotelAsync(int hotelId);
        Task<IEnumerable<Room>> GetAvailableRoomsAsync(int hotelId);
        Task<Room?> GetRoomByIdAsync(int roomId);
        Task<(bool Success, string Message)> CreateRoomAsync(CreateRoomDTO dto);
        Task<(bool Success, string Message)> UpdateRoomStatusAsync(int roomId, string status);
    }
}
