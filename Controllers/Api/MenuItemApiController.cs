using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Extensions;
using HotelERP.Models.DTOs.Menu;
using HotelERP.Models.Common;


namespace HotelERP.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MenuItemApiController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;

        public MenuItemApiController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        [HttpGet("GetAll")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var items = await _menuItemService.GetAllMenuItemsAsync();
            return Ok(ApiResponse<object>.SuccessResult(items));
        }

        [HttpGet("GetByHotel/{hotelId}")]
        public async Task<IActionResult> GetByHotel(int hotelId)
        {
            var items = await _menuItemService.GetMenuItemsByHotelAsync(hotelId);
            return Ok(ApiResponse<object>.SuccessResult(items));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _menuItemService.GetMenuItemByIdAsync(id);
            if (item == null)
                return NotFound(ApiResponse<object>.ErrorResult("Menu item not found"));

            return Ok(ApiResponse<object>.SuccessResult(item));
        }

        [HttpPost("Create")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateMenuItemDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid data"));

            var result = await _menuItemService.CreateMenuItemAsync(dto);
            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(result.MenuItem, result.Message));
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateMenuItemDTO dto)
        {
            var result = await _menuItemService.UpdateMenuItemAsync(id, dto);
            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _menuItemService.DeleteMenuItemAsync(id);
            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        
    }
}