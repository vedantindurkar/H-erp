using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelERP.Services;
using HotelERP.Models.DTOs;
using HotelERP.Models.DTOs.Order;
using HotelERP.Services.Interfaces;
using HotelERP.Models.Common;


namespace HotelERP.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderApiController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderApiController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // POST: api/OrderApi/Create
        [HttpPost("Create")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid data",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var result = await _orderService.CreateOrderAsync(dto);

            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(new
            {
                OrderId = result.Order.OrderId,
                OrderNumber = result.Order.OrderNumber,
                FinalAmount = result.Order.FinalAmount
            }, result.Message));
        }

        // PUT: api/OrderApi/UpdateStatus
        [HttpPut("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateOrderStatusDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResult("Invalid data"));

            var result = await _orderService.UpdateOrderStatusAsync(dto.OrderId, dto.Status);

            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        // GET: api/OrderApi/GetById/{id}
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound(ApiResponse<object>.ErrorResult("Order not found"));

            return Ok(ApiResponse<object>.SuccessResult(order));
        }

        // GET: api/OrderApi/GetByCustomer/{customerId}
        [HttpGet("GetByCustomer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var orders = await _orderService.GetOrdersByCustomerAsync(customerId);
            return Ok(ApiResponse<object>.SuccessResult(orders));
        }

        // GET: api/OrderApi/GetByHotel/{hotelId}
        [HttpGet("GetByHotel/{hotelId}")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<IActionResult> GetByHotel(int hotelId, [FromQuery] string status = null)
        {
            var orders = await _orderService.GetOrdersByHotelAsync(hotelId, status);
            return Ok(ApiResponse<object>.SuccessResult(orders));
        }

        // POST: api/OrderApi/AddItem
        [HttpPost("AddItem")]
        public async Task<IActionResult> AddItem([FromBody] AddOrderItemRequest request)
        {
            var result = await _orderService.AddOrderItemAsync(request.OrderId, new OrderItemDTO
            {
                MenuItemId = request.MenuItemId,
                Quantity = request.Quantity,
                SpecialRequest = request.SpecialRequest
            });

            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        // DELETE: api/OrderApi/Cancel/{id}
        [HttpDelete("Cancel/{id}")]
        public async Task<IActionResult> Cancel(int id, [FromBody] CancelOrderRequest request)
        {
            var result = await _orderService.CancelOrderAsync(id, request.Reason);

            if (!result.Success)
                return BadRequest(ApiResponse<object>.ErrorResult(result.Message));

            return Ok(ApiResponse<object>.SuccessResult(null, result.Message));
        }

        public class AddOrderItemRequest
        {
            public int OrderId { get; set; }
            public int MenuItemId { get; set; }
            public int Quantity { get; set; }
            public string SpecialRequest { get; set; }
        }

        public class CancelOrderRequest
        {
            public string Reason { get; set; }
        }
    }
}
