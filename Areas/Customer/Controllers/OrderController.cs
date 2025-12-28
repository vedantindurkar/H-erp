using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Extensions;

namespace HotelERP.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IMenuItemService _menuItemService;

        public OrderController(
            IOrderService orderService,
            ICustomerService customerService,
            IMenuItemService menuItemService)
        {
            _orderService = orderService;
            _customerService = customerService;
            _menuItemService = menuItemService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId();
            var customer = await _customerService.GetCustomerByUserIdAsync(userId);

            if (customer == null)
            {
                return NotFound();
            }

            var orders = await _orderService.GetOrdersByCustomerAsync(customer.CustomerId);
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var menuItems = await _menuItemService.GetAllMenuItemsAsync();
            ViewBag.MenuItems = menuItems;
            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // Verify this order belongs to the current user
            var userId = User.GetUserId();

            if (order.Customer.UserId != userId)
            {
                return Forbid();
            }

            return View(order);
        }
    }
}