using KulupYonetimSistemi.Data;
using KulupYonetimSistemi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KulupYonetimSistemi.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // --- GİRİŞ YAPMA (LOGIN) ---
        [HttpGet]
        public IActionResult Login()
        {
            // Eğer zaten giriş yapmışsa rolüne göre yönlendir
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            // 1. Önce ÖĞRENCİ (Users) tablosuna bakıyoruz
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Sifre == password);

            if (user != null)
            {
                // Öğrenci Bulundu -> Giriş Yap
                await SignInUser(user.Id.ToString(), user.Email, user.AdSoyad, "Ogrenci");

                // ÖĞRENCİ -> ANA SAYFAYA GİTSİN
                return RedirectToAction("Index", "Home");
            }

            // 2. Öğrenci değilse, ADMİN (Admins) tablosuna bakıyoruz
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == email && a.Sifre == password);

            if (admin != null)
            {
                // Admin Bulundu -> Giriş Yap (Rolü elle "Admin" veriyoruz)
                await SignInUser(admin.Id.ToString(), admin.Email, admin.AdSoyad, "Admin");

                // Admin giriş yaptığında son giriş tarihini güncelleyelim
                admin.SonGirisTarihi = DateTime.Now;
                await _context.SaveChangesAsync();

                // ADMİN -> YÖNETİM PANELİNE GİTSİN (DÜZELTİLEN KISIM)
                return RedirectToAction("Index", "Admin");
            }

            // İkisinde de yoksa hata ver
            ViewBag.Error = "Hatalı E-posta veya Şifre!";
            return View();
        }

        // Ortak Giriş Fonksiyonu
        private async Task SignInUser(string id, string email, string fullName, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email),
                new Claim("FullName", fullName),
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.NameIdentifier, id)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
        }

        // --- KAYIT OLMA (REGISTER) ---
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User model)
        {
            // 1. E-posta kontrolü
            bool userExists = await _context.Users.AnyAsync(u => u.Email == model.Email);
            bool adminExists = await _context.Admins.AnyAsync(a => a.Email == model.Email);

            if (userExists || adminExists)
            {
                ViewBag.Error = "Bu e-posta adresi zaten kullanımda!";
                return View(model);
            }

            // 2. Yeni Kullanıcı Ayarları
            model.Rol = "Ogrenci";

            // 3. Kaydet
            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            // 4. Yönlendir
            TempData["Success"] = "Kayıt başarılı! Lütfen giriş yapınız.";
            return RedirectToAction("Login");
        }

        // --- ÇIKIŞ YAPMA ---
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}