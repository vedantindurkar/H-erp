using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Extensions;

namespace HotelERP.Controllers
{
    [Authorize]

    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IMenuItemService _menuItemService;
        private readonly ICustomerService _customerService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            IOrderService orderService,
            IMenuItemService menuItemService,
            ICustomerService customerService,
            ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _menuItemService = menuItemService;
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId();
            var role = User.GetRole();

            IEnumerable<Models.Entities.Order> orders;

            if (role == "Customer" || role == "user")
            {
                var customer = await _customerService.GetCustomerByUserIdAsync(userId);
                if (customer == null)
                {
                    return NotFound();
                }
                orders = await _orderService.GetOrdersByCustomerAsync(customer.CustomerId);
            }
            else
            {
                var hotelId = User.GetHotelId();
                if (!hotelId.HasValue)
                {
                    return BadRequest("Hotel not found");
                }
                orders = await _orderService.GetOrdersByHotelAsync(hotelId.Value);
            }

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var hotelId = User.GetHotelId() ?? 1;
            var menuItems = await _menuItemService.GetMenuItemsByHotelAsync(hotelId);
            ViewBag.MenuItems = menuItems;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // Check authorization
            var userId = User.GetUserId();
            var role = User.GetRole();

            if (role == "Customer")
            {
                if (order.Customer.UserId != userId)
                {
                    return Forbid();
                }
            }

            return View(order);
        }
    }
}