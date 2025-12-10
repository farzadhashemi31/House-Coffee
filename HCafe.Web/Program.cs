using HCafe.Data.DbContxt;
using HCafe.Data.Repositiry;
using HCafe.Data.Repository;
using Hcafe.Service.Contraxts;
using Hcafe.Service.Services;
using HCafe.Web.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddAntiforgery();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSignalR();
#region DI
builder.Services.AddScoped(typeof(IRepository<>) , typeof(Repository<>));
builder.Services.AddScoped<ICategoryServices, CategoryServices>();
builder.Services.AddScoped<IProductServices ,ProductServices>();
builder.Services.AddScoped<IMenuServices, MenuServices>();
builder.Services.AddScoped<IProductDetailService, ProductDetailService>();
builder.Services.AddScoped<IArtificialAdditiveServices, ArtificialAdditiveServices>();
builder.Services.AddScoped<INaturalAdditiveService, NaturalAdditiveService>();
builder.Services.AddScoped<IAboutUsServices, AboutUsServices>();
builder.Services.AddScoped<ICoffeeRoastServices, CoffeeRoastServices>();

#endregion

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseAntiforgery();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();
app.MapHub<PagerHub>("/notificationHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();