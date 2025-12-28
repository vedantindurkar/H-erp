using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Extensions;
using HotelERP.Models.DTOs.Notification;
using HotelERP.Models.Common;


namespace HotelERP.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationApiController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationApiController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("GetMy")]
        public async Task<IActionResult> GetMy([FromQuery] bool unreadOnly = false)
        {
            var userId = User.GetUserId();
            var notifications = await _notificationService.GetUserNotificationsAsync(userId, unreadOnly);
            return Ok(ApiResponse<object>.SuccessResult(notifications));
        }

        [HttpGet("GetUnreadCount")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.GetUserId();
            var count = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(ApiResponse<object>.SuccessResult(new { count }));
        }

        [HttpPut("MarkAsRead/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await _notificationService.MarkAsReadAsync(id);
            if (!result)
                return NotFound(ApiResponse<object>.ErrorResult("Notification not found"));

            return Ok(ApiResponse<object>.SuccessResult(null, "Notification marked as read"));
        }

        [HttpPost("Create")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<IActionResult> Create([FromBody] CreateNotificationDTO dto)
        {
            var result = await _notificationService.CreateNotificationAsync(dto);
            if (!result)
                return BadRequest(ApiResponse<object>.ErrorResult("Failed to create notification"));

            return Ok(ApiResponse<object>.SuccessResult(null, "Notification created"));
        }
    }
}