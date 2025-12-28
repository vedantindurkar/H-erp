using HotelERP.Models.Entities;
using HotelERP.Models.DTOs;
using HotelERP.Repositories;
using HotelERP.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HotelERP.Repositories.Interfaces;
using HotelERP.Models.DTOs.Order;
using HotelERP.Models.DTOs.Notification;



namespace HotelERP.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;

        public OrderService(
            IUnitOfWork unitOfWork,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
        }

        public async Task<(bool Success, string Message, Order Order)> CreateOrderAsync(CreateOrderDTO dto)
        {
            var strategy = _unitOfWork.Context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _unitOfWork.BeginTransactionAsync();

                try
                {
                    var orderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";

                    var order = new Order
                    {
                        OrderNumber = orderNumber,
                        CustomerId = dto.CustomerId,
                        HotelId = dto.HotelId,
                        RoomId = dto.RoomId,
                        OrderType = dto.OrderType,
                        OrderStatus = "Pending",
                        SpecialInstructions = dto.SpecialInstructions,
                        CreatedBy = dto.CreatedBy,
                        OrderDate = DateTime.Now,
                        TotalAmount = 0,
                        FinalAmount = 0
                    };

                    await _unitOfWork.Orders.AddAsync(order);
                    await _unitOfWork.SaveAsync();

                    decimal totalAmount = 0;

                    foreach (var item in dto.OrderItems)
                    {
                        var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(item.MenuItemId);

                        var itemTotal = menuItem.Price * item.Quantity;

                        var orderItem = new OrderItem
                        {
                            OrderId = order.OrderId,
                            MenuItemId = item.MenuItemId,
                            ItemName = menuItem.ItemName,
                            Quantity = item.Quantity,
                            UnitPrice = menuItem.Price,
                            TotalPrice = itemTotal,
                            SpecialRequest = item.SpecialRequest,
                            Status = "Pending"
                        };

                        await _unitOfWork.OrderItems.AddAsync(orderItem);
                        totalAmount += itemTotal;
                    }

                    order.TotalAmount = totalAmount;
                    order.TaxAmount = totalAmount * 0.18m;
                    order.DiscountAmount = dto.DiscountAmount;
                    order.FinalAmount = order.TotalAmount + order.TaxAmount - order.DiscountAmount;

                    _unitOfWork.Orders.Update(order);
                    await _unitOfWork.SaveAsync();

                    await transaction.CommitAsync();

                    await _notificationService.CreateNotificationAsync(new CreateNotificationDTO
                    {
                        UserId = dto.CreatedBy,
                        Title = "Order Created",
                        Message = $"Your order {orderNumber} has been created successfully",
                        NotificationType = "Success",
                        RelatedEntityType = "Order",
                        RelatedEntityId = order.OrderId
                    });

                    return (true, "Order created successfully", order);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return (false, $"Failed to create order: {ex.Message}", null);
                }
            });
        }


        public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                return (false, "Order not found");

            order.OrderStatus = status;
            order.ModifiedDate = DateTime.Now;

            if (status == "Completed")
                order.CompletedDate = DateTime.Now;
            else if (status == "Cancelled")
                order.CancelledDate = DateTime.Now;

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveAsync();

            return (true, "Order status updated successfully");
        }

        public async Task<(bool Success, string Message)> CancelOrderAsync(int orderId, string reason)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                return (false, "Order not found");

            if (order.OrderStatus == "Completed" || order.OrderStatus == "Cancelled")
                return (false, "Cannot cancel this order");

            order.OrderStatus = "Cancelled";
            order.CancelledDate = DateTime.Now;
            order.CancellationReason = reason;

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveAsync();

            return (true, "Order cancelled successfully");
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _unitOfWork.Orders.Query()
                .Include(o => o.Customer).ThenInclude(c => c.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Payments)
                .Include(o => o.Room)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<IEnumerable<Order>> GetOrdersByCustomerAsync(int customerId)
        {
            return await _unitOfWork.Orders.Query()
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByHotelAsync(int hotelId, string status = null)
        {
            var query = _unitOfWork.Orders.Query()
                .Include(o => o.Customer).ThenInclude(c => c.User)
                .Include(o => o.OrderItems)
                .Where(o => o.HotelId == hotelId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.OrderStatus == status);

            return await query.OrderByDescending(o => o.OrderDate).ToListAsync();
        }

        public async Task<(bool Success, string Message)> AddOrderItemAsync(int orderId, OrderItemDTO dto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                return (false, "Order not found");

            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(dto.MenuItemId);
            if (menuItem == null)
                return (false, "Menu item not found");

            var itemTotal = menuItem.Price * dto.Quantity;

            var orderItem = new OrderItem
            {
                OrderId = orderId,
                MenuItemId = dto.MenuItemId,
                ItemName = menuItem.ItemName,
                Quantity = dto.Quantity,
                UnitPrice = menuItem.Price,
                TotalPrice = itemTotal,
                SpecialRequest = dto.SpecialRequest
            };

            await _unitOfWork.OrderItems.AddAsync(orderItem);
            await _unitOfWork.SaveAsync();

            await CalculateOrderTotalAsync(orderId);

            return (true, "Item added successfully");
        }

        public async Task<decimal> CalculateOrderTotalAsync(int orderId)
        {
            var orderItems = await _unitOfWork.OrderItems.FindAsync(oi => oi.OrderId == orderId);
            var totalAmount = orderItems.Sum(oi => oi.TotalPrice);

            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            order.TotalAmount = totalAmount;
            order.TaxAmount = totalAmount * 0.18m;
            order.FinalAmount = order.TotalAmount + order.TaxAmount - order.DiscountAmount;

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveAsync();

            return order.FinalAmount;
        }
    }
}
