using Microsoft.EntityFrameworkCore;
using SchoolPortal.Data;

namespace SchoolPortal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register ApplicationDbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();


            // Execute migrations automatically at startup with a safe retry loop
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                for (int i = 0; i < 6; i++)
                {
                    try
                    {
                        var context = services.GetRequiredService<ApplicationDbContext>();
                        context.Database.Migrate();
                        break; // Break the loop if migration succeeds
                    }
                    catch (Exception)
                    {
                        if (i == 5) throw; // Rethrow if it fails completely after 30 seconds
                        Thread.Sleep(5000); // Wait 5 seconds for SQL Server container initialization
                    }
                }
            }

            app.Run();
        }
    }
}
