using Microsoft.EntityFrameworkCore;
using RafflePortal.DataServices.EntityFrameworkCore.Context;
using RafflePortal.DataServices.EntityFrameworkCore.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Connection string appsettings.json'dan alınır
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
    throw new Exception("Connection string bulunamadı!");

// DbContext DI container’a eklenir
builder.Services.AddDbContext<RafflePortaldbContext>(options =>
    options.UseSqlServer(connectionString));

// Repository’ler
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<RaffleEntryRepository>();

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Middleware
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
