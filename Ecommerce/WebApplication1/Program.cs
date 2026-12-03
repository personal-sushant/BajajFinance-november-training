using EO.Application.Contracts;
using EO.Application.Services;
using EO.Dal;
using EO.Services;
using Microsoft.EntityFrameworkCore;
using PO.Repository;

namespace EO.WebUI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        // 2. Register DbContext
        builder.Services.AddDbContext<FlipkartDbContext>(options =>
        {
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")
            );
        });

        builder.Services.AddScoped(
          typeof(ICommonRepository<>),
          typeof(CommonRepository<>)
        );

        builder.Services.AddScoped<CustomerService>();
        builder.Services.AddScoped<ShipperService>();
        builder.Services.AddScoped<SupplierService>();
        builder.Services.AddScoped<EmployeeService>();
        builder.Services.AddScoped<CategoryService>();
        builder.Services.AddScoped<ProductService>();
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "orderDetails",
            pattern: "orderdetails/{id?}",
            defaults: new { controller = "OrderDetail", action = "GetById" });
        app.MapControllerRoute(
            name: "orderDetailsTypo",
            pattern: "orderdtails/{id?}",
            defaults: new { controller = "OrderDetail", action = "GetById" });
        app.MapControllerRoute(
            name: "entityById",
            pattern: "{controller}/{id}",
            defaults: new { action = "GetById" });
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
