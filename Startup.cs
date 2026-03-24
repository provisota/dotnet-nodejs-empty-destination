using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MigrationProject
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Register DbContext with a connection string
            services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer("Your_Connection_String_Here"));

            // Register repository interfaces and implementations
            services.AddScoped<IOrderRepository, OrderRepository>();

            // Register service interfaces and implementations
            services.AddScoped<IOrderService, OrderService>();

            // Add SessionLocal database session factory
            services.AddSingleton<ISessionFactory>(provider => 
                new SessionLocal("Your_Connection_String_Here"));
        }

        public void Configure()
        {
            // Configure application pipeline if needed
        }
    }
}
