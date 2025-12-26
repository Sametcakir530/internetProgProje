using KulupYonetimSistemi.Data;
using KulupYonetimSistemi.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsý
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Repository Baðýmlýlýðýný Ekleme
// ÖNEMLÝ: Oluþturduðumuz sýnýfýn adý 'Repository' olduðu için buraya 'Repository' yazýyoruz.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// 3. Oturum ve Kimlik Doðrulama Ayarlarý
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(); // Session servisini ekle

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login"; // Giriþ yapmamýþ kullanýcýyý buraya atar
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // 1 saat sonra oturum düþer
        options.AccessDeniedPath = "/Auth/Login"; // Yetkisiz giriþ denemesi
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 4. Middleware (Ara Yazýlým) Sýralamasý
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ÖNEMLÝ: Sýralama böyle olmalý -> Session > Authentication > Authorization
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Event}/{action=Index}/{id?}");

app.Run();