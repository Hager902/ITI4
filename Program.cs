using Microsoft.EntityFrameworkCore;
using StudentPortalWeb.Models;
using StudentPortalWeb.Services;

namespace StudentPortalWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<StudentPortalContext>(options =>
               options.UseSqlite("Data Source=/Users/fathy/course1/ConsoleApp1/StudentPortal.db"));

            builder.Services.AddTransient<IHagerStampService, HagerStampService>();  // Lab ID: 15, 15 mod 3 = 0

            var app = builder.Build();

            app.Use(async (context, next) =>{
                var path = context.Request.Path;
                Console.WriteLine($"[START] {path}");

                if (path.ToString().Contains("/audit-15")){
                    Console.WriteLine($"[AUDIT] Hager Fathy saw a request for {path}");
                }

                await next.Invoke();

                Console.WriteLine($"[END] {path}");
            });

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}



