using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Data;
using MyApp.Services;
using MyApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MyApp
{
    public class Startup
    {
        // Configure services for dependency injection
        public void ConfigureServices(IServiceCollection services)
        {
            // ApplicationDbContext registration
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer("YourConnectionStringHere"));

            // Service registrations
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            // Add controllers
            services.AddControllers();

            // Add other middleware services (if required)
            services.AddScoped<ErrorHandlingMiddleware>();
            services.AddScoped<ResponseFormattingMiddleware>();
        }

        // Configure middleware pipeline
        public void Configure(IApplicationBuilder app)
        {
            // Add middleware for exception management
            app.UseMiddleware<ErrorHandlingMiddleware>();

            // Add middleware for standardized responses
            app.UseMiddleware<ResponseFormattingMiddleware>();

            // Use routing
            app.UseRouting();

            // Map controllers
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
