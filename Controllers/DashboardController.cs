using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelERP.Services;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs.Dashboard;
using HotelERP.Repositories.Interfaces;
using HotelERP.Models.Common;

namespace HotelERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class DashboardController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IOrderService orderService, IUnitOfWork unitOfWork)
        {
            _orderService = orderService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var hotelIdClaim = User.FindFirst("HotelId")?.Value;
            if (string.IsNullOrEmpty(hotelIdClaim))
                return BadRequest("Hotel not found");

            var hotelId = int.Parse(hotelIdClaim);

            // Get dashboard statistics
            var stats = await GetDashboardStatsAsync(hotelId);

            return View(stats);
        }

        private async Task<DashboardStatsDTO> GetDashboardStatsAsync(int hotelId)
        {
            var orders = await _orderService.GetOrdersByHotelAsync(hotelId);
            var today = DateTime.Today;

            var stats = new DashboardStatsDTO
            {
                TotalOrders = orders.Count(),
                PendingOrders = orders.Count(o => o.OrderStatus == "Pending"),
                CompletedOrders = orders.Count(o => o.OrderStatus == "Completed"),
                CancelledOrders = orders.Count(o => o.OrderStatus == "Cancelled"),
                TotalRevenue = orders.Where(o => o.OrderStatus == "Completed").Sum(o => o.FinalAmount),
                TodayRevenue = orders.Where(o => o.OrderStatus == "Completed" && o.OrderDate.Date == today)
                                    .Sum(o => o.FinalAmount)
            };

            return stats;
        }

        // GET: Admin/Dashboard/GetStats (AJAX endpoint)
        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var hotelIdClaim = User.FindFirst("HotelId")?.Value;
            if (string.IsNullOrEmpty(hotelIdClaim))
                return BadRequest(ApiResponse<object>.ErrorResult("Hotel not found"));

            var hotelId = int.Parse(hotelIdClaim);
            var stats = await GetDashboardStatsAsync(hotelId);

            return Ok(ApiResponse<DashboardStatsDTO>.SuccessResult(stats));
        }
    }
}
