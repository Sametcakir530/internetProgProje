using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KulupYonetimSistemi.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace KulupYonetimSistemi.Controllers
{
    [Authorize] // Sadece giriş yapmış kullanıcılar girebilir
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Profile()
        {
            // Giriş yapmış kullanıcının ID'sini al
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Auth");

            int userId = int.Parse(userIdStr);

            // Kullanıcının kayıtlarını ve ilgili etkinlik bilgilerini çek
            var myRegistrations = await _context.EventRegistrations
                .Include(r => r.Event)
                .ThenInclude(e => e.Club)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.KayitTarihi)
                .ToListAsync();

            return View(myRegistrations);
        }
    }
}