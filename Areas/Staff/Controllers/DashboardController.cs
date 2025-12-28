using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Extensions;

namespace HotelERP.Areas.Staff.Controllers
{
    [Area("Staff")]
    [Authorize(Roles = "Staff")]
    public class DashboardController : Controller
    {
        private readonly IOrderService _orderService;

        public DashboardController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            var hotelId = User.GetHotelId();
            if (!hotelId.HasValue)
            {
                return BadRequest("Hotel not found");
            }

            var pendingOrders = await _orderService.GetOrdersByHotelAsync(hotelId.Value, "Pending");
            return View(pendingOrders);
        }
    }
}
