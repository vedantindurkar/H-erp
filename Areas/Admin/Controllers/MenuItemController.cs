using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Extensions;
using HotelERP.Models.DTOs.Menu;
using HotelERP.Repositories.Interfaces;

namespace HotelERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class MenuItemController : Controller
    {
        private readonly IMenuItemService _menuItemService;
        private readonly IUnitOfWork _unitOfWork;

        public MenuItemController(IMenuItemService menuItemService, IUnitOfWork unitOfWork)
        {
            _menuItemService = menuItemService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var hotelId = User.GetHotelId() ?? 1;
            var menuItems = await _menuItemService.GetMenuItemsByHotelAsync(hotelId);
            return View(menuItems);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMenuItemDTO model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _unitOfWork.Categories.GetAllAsync();
                ViewBag.Categories = categories;
                return View(model);
            }

            model.HotelId = User.GetHotelId() ?? 1;
            var result = await _menuItemService.CreateMenuItemAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                var categories = await _unitOfWork.Categories.GetAllAsync();
                ViewBag.Categories = categories;
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _menuItemService.GetMenuItemByIdAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }

            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.Categories = categories;

            var model = new CreateMenuItemDTO
            {
                HotelId = menuItem.HotelId,
                CategoryId = menuItem.CategoryId,
                ItemName = menuItem.ItemName,
                Description = menuItem.Description,
                Price = menuItem.Price,
                ItemType = menuItem.ItemType,
                ImageUrl = menuItem.ImageUrl,
                PreparationTime = menuItem.PreparationTime
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateMenuItemDTO model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _unitOfWork.Categories.GetAllAsync();
                ViewBag.Categories = categories;
                return View(model);
            }

            var result = await _menuItemService.UpdateMenuItemAsync(id, model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                var categories = await _unitOfWork.Categories.GetAllAsync();
                ViewBag.Categories = categories;
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}