using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Extensions;

namespace HotelERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index(string? status = null)
        {
            var hotelId = User.GetHotelId();
            if (!hotelId.HasValue)
            {
                return BadRequest("Hotel not found");
            }

            var orders = await _orderService.GetOrdersByHotelAsync(hotelId.Value, status);
            ViewBag.Status = status;
            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
