using HotelERP.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
namespace HotelERP.Repositories.Interfaces; public interface IUnitOfWork : IDisposable { IRepository<Hotel> Hotels { get; } IRepository<Role> Roles { get; } IRepository<User> Users { get; } IRepository<Customer> Customers { get; } IRepository<Room> Rooms { get; } IRepository<Category> Categories { get; } IRepository<MenuItem> MenuItems { get; } IRepository<Order> Orders { get; } IRepository<OrderItem> OrderItems { get; } IRepository<Payment> Payments { get; } IRepository<RoomBooking> RoomBookings { get; } IRepository<Notification> Notifications { get; } IRepository<AuditLog> AuditLogs { get; } Task<IDbContextTransaction> BeginTransactionAsync(); int Save(); Task<int> SaveAsync(); void BeginTransaction(); void Commit(); void Rollback(); DbContext DbContext { get; }
    DbContext Context { get; }
}