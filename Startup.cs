using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

namespace YourNamespace
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Configuring services and dependency injection
        public void ConfigureServices(IServiceCollection services)
        {
            // Add application DbContext with SQL Server
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(_configuration.GetConnectionString("DefaultConnection")));

            // Register application services
            services.AddScoped<IYourService, YourServiceImplementation>();

            // Register application repositories
            services.AddScoped<IYourRepository, YourRepositoryImplementation>();

            // Add controllers
            services.AddControllers();

            // Add custom middleware services if needed
            services.AddTransient<PerformanceMiddleware>();
        }

        // Configuring middleware
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Add custom exception handling middleware
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Add performance optimization middleware
            app.UseMiddleware<PerformanceMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
