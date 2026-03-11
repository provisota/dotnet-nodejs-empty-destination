using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using YourNamespace.Data;
using YourNamespace.Services;
using YourNamespace.Repositories;

namespace YourNamespace
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Register ApplicationDbContext with connection string from configuration
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer("YourConnectionStringHere"));

            // Register services and repositories
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            // Add controllers
            services.AddControllers();

            // Add input validation or other middleware as required
            services.AddMvc(options =>
            {
                options.Filters.Add(new Microsoft.AspNetCore.Mvc.Filters.ValidateAntiForgeryTokenAttribute());
            });
        }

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

            // Input sanitation middleware
            app.Use((context, next) =>
            {
                // Example sanitizer, modify as needed
                foreach (var key in context.Request.Form.Keys)
                {
                    context.Request.Form[key] = SanitizeInput(context.Request.Form[key]);
                }
                return next();
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        private string SanitizeInput(string input)
        {
            // Simple sanitization logic; modify for your requirements
            return input.Replace("<", "&lt;").Replace(">", "&gt;");
        }
    }
}
