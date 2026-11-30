using GymManagement.Contexts;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(); // Register Built-in MVC Services
            // DI Container
            //builder.Services.
            //builder.Services.AddKeyedScoped<IPlanRepository, PlanRepository>("Repo");
            //builder.Services.AddKeyedScoped<IPlanRepository, TestPlanRepository>("Test");

            //builder.Services.AddScoped<IPlanRepository, PlanRepository>(); // Register PlanRepository   (comment end cut off in frame)
            // Built-in Service --> Built-in Functions
            // Libray Service --> Extension Functions (Inside The Package...)
            // User-Defined Services
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>(); // NOT SEEN as final text (frame p06:111 shows the user typing this)
            builder.Services.AddDbContext<GymDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); // string name cut off in frame; matches appsettings
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();   // NOT SEEN IN VIDEO: rest of pipeline = standard template
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
