using HotelERP.Data;
using HotelERP.Services.Interfaces;
using HotelERP.Services.Implementations;
using HotelERP.Repositories.Interfaces;
using HotelERP.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using HotelERP.Repositories;

namespace HotelERP.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register all application services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IMenuItemService, MenuItemService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<INotificationService, NotificationService>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        public static IServiceCollection AddDatabaseContext(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(5);
                        sqlOptions.CommandTimeout(60);
                    }
                ));

            return services;
        }
    }
}