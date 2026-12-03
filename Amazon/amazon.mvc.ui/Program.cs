using amazon.dal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using amazon.application;
using amazon.infrastructure;
using amazon.mvc.ui.Data;
using Microsoft.AspNetCore.Identity;
using QuestPDF.Infrastructure;
namespace amazon.mvc.ui
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("GeoLocation", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["GeoLocation:BaseUrl"] ?? "https://ipapi.co/");
    client.Timeout = TimeSpan.FromSeconds(2);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("AmazonMvcUi/1.0");
});

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<amazon.mvc.ui.Filters.CancelOrderFilter>();

            builder.Services.AddDbContext<AmazonDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("AmazonConnectionString"));
                options.ConfigureWarnings(warnings =>
                    warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
            });
            builder.Services.AddDbContext<SecurityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("AmazonConnectionString"));
            });
            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false).AddRoles<IdentityRole>().AddEntityFrameworkStores<SecurityDbContext>();
            builder.Services.AddInfrastructureRegistrations();
            builder.Services.AddServiceRegistrations();
            builder.Services.AddRazorPages();
            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient();
            QuestPDF.Settings.License = LicenseType.Community;
            builder.Services.AddSession(sessionConfig =>
            {
                sessionConfig.Cookie.HttpOnly = true;
                sessionConfig.Cookie.IsEssential = true;
                //sessionConfig.Cookie.Expiration = new TimeSpan(00, 10, 00);

            });
            var app = builder.Build();

app.UseExceptionHandler("/Error");
app.UseMiddleware<amazon.mvc.ui.Middleware.GeoLocationMiddleware>();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
           
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapRazorPages();


            #region Seed Security Data
            // Apply pending application-database migrations before the application
            // starts handling requests. This creates the Orders and OrderItems
            // tables required by the payment confirmation flow.
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AmazonDbContext>();
                await dbContext.Database.MigrateAsync();
                await dbContext.Database.ExecuteSqlRawAsync(
                    "IF COL_LENGTH('Orders', 'DeliveryStatus') IS NULL ALTER TABLE [Orders] ADD [DeliveryStatus] nvarchar(32) NOT NULL CONSTRAINT [DF_Orders_DeliveryStatus] DEFAULT 'Pending';");
            }

            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var roles = new[] { "Admin", "Customer" };
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }
            }
            //Creating Users  - This block will get executed everytime the application starts/restarts. We are seeding the users
            //using (var scope = app.Services.CreateScope())
            //{
            //    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            //    string adminUser = "admin@ecommerce.com";
            //    string adminPassword = "Welcome@123";
            //    if (await userManager.FindByEmailAsync(adminUser) == null)
            //    {
            //        var user = new IdentityUser(adminUser) { UserName = adminUser, Email = adminUser };
            //        await userManager.CreateAsync(user, adminPassword);
            //        await userManager.AddToRoleAsync(user, "Admin");
            //    }
            //}
            using (var scope = app.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                string adminUser = "admin@ecommerce.com";
                string adminPassword = "Welcome@123";

                if (await userManager.FindByEmailAsync(adminUser) == null)
                {
                    var user = new ApplicationUser { UserName = adminUser, Email = adminUser };
                    var result = await userManager.CreateAsync(user, adminPassword);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Admin");
                    }
                }
            }
            #endregion




            app.Run();
        }
    }
}
