using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Room;
using HotelERP.Models.Common;


namespace HotelERP.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomApiController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomApiController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet("GetByHotel/{hotelId}")]
        public async Task<IActionResult> GetByHotel(int hotelId)
        {
            var rooms = await _roomService.GetRoomsByHotelAsync(hotelId);
            return Ok(ApiResponse<object>.SuccessResult(rooms));
        }

        [HttpGet("GetAvailable/{hotelId}")]
        public async Task<IActionResult> GetAvailable(int hotelId)
        {
            var rooms = await _roomService.GetAvailableRoomsAsync(hotelId);
            return Ok(ApiResponse<object>.SuccessResult(rooms));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
                return NotFound(ApiResponse<object>.ErrorResult("Room not found"));

            return Ok(ApiResponse<object>.SuccessResult(room));
        }

        [HttpPost("Create")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateRoomDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid data"));

            var result = await _roomService.CreateRoomAsync(dto);
            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        [HttpPut("UpdateStatus/{id}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRoomStatusRequest request)
        {
            var result = await _roomService.UpdateRoomStatusAsync(id, request.Status);
            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        public class UpdateRoomStatusRequest
        {
            public string Status { get; set; } = string.Empty;
        }
    }
}
