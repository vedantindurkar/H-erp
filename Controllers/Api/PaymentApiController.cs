using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HotelERP.Services.Interfaces;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Payment;
using HotelERP.Models.Common;


namespace HotelERP.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentApiController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentApiController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("Process")]
        public async Task<IActionResult> Process([FromBody] ProcessPaymentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid data"));

            var result = await _paymentService.ProcessPaymentAsync(dto);
            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(result.Payment, result.Message));
        }

        [HttpGet("GetByOrder/{orderId}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var payments = await _paymentService.GetPaymentsByOrderAsync(orderId);
            return Ok(ApiResponse<object>.SuccessResult(payments));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null)
                return NotFound(ApiResponse<object>.ErrorResult("Payment not found"));

            return Ok(ApiResponse<object>.SuccessResult(payment));
        }
    }
}