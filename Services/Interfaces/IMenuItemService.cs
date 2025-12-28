using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Menu;

namespace HotelERP.Services.Interfaces
{
    public interface IMenuItemService
    {
        Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync();
        Task<IEnumerable<MenuItem>> GetMenuItemsByHotelAsync(int hotelId);
        Task<IEnumerable<MenuItem>> GetMenuItemsByCategoryAsync(int categoryId);
        Task<MenuItem?> GetMenuItemByIdAsync(int menuItemId);
        Task<(bool Success, string Message, MenuItem? MenuItem)> CreateMenuItemAsync(CreateMenuItemDTO dto);
        Task<(bool Success, string Message)> UpdateMenuItemAsync(int menuItemId, CreateMenuItemDTO dto);
        Task<(bool Success, string Message)> DeleteMenuItemAsync(int menuItemId);
    }
}
