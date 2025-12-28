using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Repositories.Interfaces;
using HotelERP.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HotelERP.Models.DTOs.Menu;

namespace HotelERP.Services.Implementations
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MenuItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync()
        {
            return await _unitOfWork.MenuItems.Query()
                .Include(m => m.Category)
                .Where(m => m.IsAvailable)
                .ToListAsync();
        }

        public async Task<IEnumerable<MenuItem>> GetMenuItemsByHotelAsync(int hotelId)
        {
            return await _unitOfWork.MenuItems.Query()
                .Include(m => m.Category)
                .Where(m => m.HotelId == hotelId && m.IsAvailable)
                .ToListAsync();
        }

        public async Task<IEnumerable<MenuItem>> GetMenuItemsByCategoryAsync(int categoryId)
        {
            return await _unitOfWork.MenuItems.Query()
                .Where(m => m.CategoryId == categoryId && m.IsAvailable)
                .ToListAsync();
        }

        public async Task<MenuItem?> GetMenuItemByIdAsync(int menuItemId)
        {
            return await _unitOfWork.MenuItems.Query()
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.MenuItemId == menuItemId);
        }

        public async Task<(bool Success, string Message, MenuItem? MenuItem)> CreateMenuItemAsync(CreateMenuItemDTO dto)
        {
            var menuItem = new MenuItem
            {
                HotelId = dto.HotelId,
                CategoryId = dto.CategoryId,
                ItemName = dto.ItemName,
                Description = dto.Description,
                Price = dto.Price,
                ItemType = dto.ItemType,
                ImageUrl = dto.ImageUrl,
                PreparationTime = dto.PreparationTime,
                IsAvailable = true,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.MenuItems.AddAsync(menuItem);
            await _unitOfWork.SaveAsync();

            return (true, "Menu item created successfully", menuItem);
        }

        public async Task<(bool Success, string Message)> UpdateMenuItemAsync(int menuItemId, CreateMenuItemDTO dto)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(menuItemId);
            if (menuItem == null)
                return (false, "Menu item not found");

            menuItem.ItemName = dto.ItemName;
            menuItem.Description = dto.Description;
            menuItem.Price = dto.Price;
            menuItem.ItemType = dto.ItemType;
            menuItem.CategoryId = dto.CategoryId;
            menuItem.PreparationTime = dto.PreparationTime;
            menuItem.ModifiedDate = DateTime.Now;

            if (!string.IsNullOrEmpty(dto.ImageUrl))
                menuItem.ImageUrl = dto.ImageUrl;

            _unitOfWork.MenuItems.Update(menuItem);
            await _unitOfWork.SaveAsync();

            return (true, "Menu item updated successfully");
        }

        public async Task<(bool Success, string Message)> DeleteMenuItemAsync(int menuItemId)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(menuItemId);
            if (menuItem == null)
                return (false, "Menu item not found");

            menuItem.IsAvailable = false;
            menuItem.ModifiedDate = DateTime.Now;

            _unitOfWork.MenuItems.Update(menuItem);
            await _unitOfWork.SaveAsync();

            return (true, "Menu item deleted successfully");
        }
    }
}