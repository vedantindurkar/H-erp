using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Extensions;
using HotelERP.Models.Common;

namespace HotelERP.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerApiController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerApiController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("GetAll")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            return Ok(ApiResponse<object>.SuccessResult(customers));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
                return NotFound(ApiResponse<object>.ErrorResult("Customer not found"));

            // Check if user is accessing their own data
            var userId = User.GetUserId();
            if (customer.UserId != userId && !User.IsStaff())
                return Forbid();

            return Ok(ApiResponse<object>.SuccessResult(customer));
        }

        [HttpGet("GetByUser/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var customer = await _customerService.GetCustomerByUserIdAsync(userId);
            if (customer == null)
                return NotFound(ApiResponse<object>.ErrorResult("Customer not found"));

            return Ok(ApiResponse<object>.SuccessResult(customer));
        }
    }
}