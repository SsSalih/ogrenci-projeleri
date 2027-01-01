using MasaLand.Data;
using Microsoft.EntityFrameworkCore;
using System;


var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// MVC controller + view servisi
var mvcBuilder = builder.Services.AddControllersWithViews();
                                 //.AddRazorRuntimeCompilation();devolopment modda kullanılmalı anlık değişmeleri gösterdiği için yoksa sayfayı yorar ve güvenlik ihlali

if(builder.Environment.IsDevelopment())
{
    // Development ortamında Razor sayfalarını derleme
    mvcBuilder.AddRazorRuntimeCompilation();
}

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ← Burası önemli!

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
