using Microsoft.EntityFrameworkCore;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Repository;
using WebBanDoDienTu.Resposity;

namespace WebBanDoDienTu
{ 
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);
			var connectionString = builder.Configuration.GetConnectionString("DbConnection");
			builder.Services.AddDbContext<WebDbContext>(options => options.UseSqlServer(connectionString));
			// Add services to the container.
			builder.Services.AddControllersWithViews();
		//builder.Services.AddScoped<IProductRepository, MockProductRepository>();
			builder.Services.AddScoped<ILoaiSpRepository, MockLoaiSpRepository>();
            builder.Services.AddScoped<IProductCategoryRepository, MockProductCategoryRepository>();
            builder.Services.AddDistributedMemoryCache();
			builder.Services.AddSession();
			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Home/Error");
				// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseStaticFiles();
			 
            app.UseSession();
            app.UseRouting();

			app.UseAuthorization();
			//app.UseSession();

			app.MapControllerRoute(
				name: "default",
                //pattern: "{controller=Access}/{action=Login}/{id?}");0
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
		}
			
		}
}