using Microsoft.AspNetCore.Mvc;
using HotelERP.Extensions;

namespace HotelERP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var role = User.GetRole();

                // Redirect based on role
                return role switch
                {
                    "Admin" or "Manager" => RedirectToAction("Index", "Dashboard", new { area = "Admin" }),
                    "Staff" => RedirectToAction("Index", "Dashboard", new { area = "Staff" }),
                    "Customer" => RedirectToAction("Index", "Dashboard", new { area = "Customer" }),
                    _ => View()
                };
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}