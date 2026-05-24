using GradesApp.Services;
using Microsoft.EntityFrameworkCore;
using SchoolPortal.Data;

namespace GradesApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // 1. Register DbContext
            builder.Services.AddDbContext<GradesDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 2. Register Configured Typed HttpClient
            builder.Services.AddHttpClient<StudentHttpClientService>(client =>
            {
                var baseUrl = builder.Configuration["StudentsServiceSettings:BaseUrl"] ?? "http://localhost:5001";
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(5);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // 3. Auto-Migration Loop Handler
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                for (int i = 0; i < 6; i++)
                {
                    try
                    {
                        var context = services.GetRequiredService<GradesDbContext>();
                        context.Database.Migrate();
                        break;
                    }
                    catch (Exception)
                    {
                        if (i == 5) throw;
                        Thread.Sleep(5000); 
                    }
                }
            }

            app.Run();
        }
    }
}
