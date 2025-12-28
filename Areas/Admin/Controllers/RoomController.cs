using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Extensions;
using HotelERP.Models.DTOs.Room;

namespace HotelERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        public async Task<IActionResult> Index()
        {
            var hotelId = User.GetHotelId() ?? 1;
            var rooms = await _roomService.GetRoomsByHotelAsync(hotelId);
            return View(rooms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoomDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.HotelId = User.GetHotelId() ?? 1;
            var result = await _roomService.CreateRoomAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}