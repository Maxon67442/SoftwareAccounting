using Microsoft.EntityFrameworkCore;
using SoftwareAccounting.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<КонтекстБД>(options =>
    options.UseSqlite("Data Source=software.db"));

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Компьютеры}/{action=Index}/{id?}");

app.Run();
