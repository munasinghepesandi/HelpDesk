using HelpDesk.Data;
using Microsoft.EntityFrameworkCore;
using HelpDesk.Repositories;
using HelpDesk.Services;

namespace HelpDesk.Data
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var contentRoot = Directory.GetCurrentDirectory();
            if (!Directory.Exists(Path.Combine(contentRoot, "wwwroot")))
            {
                if (Directory.Exists(Path.Combine(AppContext.BaseDirectory, "wwwroot")))
                {
                    contentRoot = AppContext.BaseDirectory;
                }
                else
                {
                    var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
                    if (Directory.Exists(Path.Combine(projectDir, "wwwroot")))
                    {
                        contentRoot = projectDir;
                    }
                }
            }

            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = args,
                ContentRootPath = contentRoot,
                WebRootPath = Path.Combine(contentRoot, "wwwroot")
            });

            // Optional local override file (gitignored) so DB credentials stay out of source control
            builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found. " +
                    "Configure ConnectionStrings:DefaultConnection in appsettings.json or appsettings.Local.json.");
            }

            ServerVersion serverVersion;
            try
            {
                serverVersion = ServerVersion.AutoDetect(connectionString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Connection Error: {ex.Message}");
                Console.WriteLine("Please ensure:");
                Console.WriteLine("  1. MySQL server is running on localhost:3306");
                Console.WriteLine("  2. Database 'srt' exists (run database/helpdesk_schema.sql)");
                Console.WriteLine("  3. 'root' user password is correct in appsettings.Local.json or appsettings.json");
                throw;
            }

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(connectionString, serverVersion));

            builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
            builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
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

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=ServiceRequests}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
