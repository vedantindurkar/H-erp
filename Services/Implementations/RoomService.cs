using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Repositories.Interfaces;
using HotelERP.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HotelERP.Models.DTOs.Room;

namespace HotelERP.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _unitOfWork.Rooms.Query()
                .Include(r => r.Hotel)
                .Where(r => r.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByHotelAsync(int hotelId)
        {
            return await _unitOfWork.Rooms.Query()
                .Where(r => r.HotelId == hotelId && r.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(int hotelId)
        {
            return await _unitOfWork.Rooms.Query()
                .Where(r => r.HotelId == hotelId && r.Status == "Available" && r.IsActive)
                .ToListAsync();
        }

        public async Task<Room?> GetRoomByIdAsync(int roomId)
        {
            return await _unitOfWork.Rooms.Query()
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);
        }

        public async Task<(bool Success, string Message)> CreateRoomAsync(CreateRoomDTO dto)
        {
            // Check if room number already exists
            var existingRoom = await _unitOfWork.Rooms.Query()
                .FirstOrDefaultAsync(r => r.HotelId == dto.HotelId && r.RoomNumber == dto.RoomNumber);

            if (existingRoom != null)
                return (false, "Room number already exists");

            var room = new Room
            {
                HotelId = dto.HotelId,
                RoomNumber = dto.RoomNumber,
                RoomType = dto.RoomType,
                Floor = dto.Floor,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description,
                Status = "Available",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Rooms.AddAsync(room);
            await _unitOfWork.SaveAsync();

            return (true, "Room created successfully");
        }

        public async Task<(bool Success, string Message)> UpdateRoomStatusAsync(int roomId, string status)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(roomId);
            if (room == null)
                return (false, "Room not found");

            room.Status = status;
            room.ModifiedDate = DateTime.Now;

            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.SaveAsync();

            return (true, "Room status updated successfully");
        }
    }
}