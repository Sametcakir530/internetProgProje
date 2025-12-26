using internetProgProje.Models;
using KulupYonetimSistemi.Data; // Proje namespace'inize dikkat edin
using KulupYonetimSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace KulupYonetimSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Yaklaþan Etkinlikler (En yakýn tarihli 6 tanesi)
            // Tarihi bugünden büyük olanlarý getir, tarihe göre sýrala, ilk 6'yý al.
            var upcomingEvents = await _context.Events
                .Include(e => e.Club) // Kulüp adýný göstermek için
                .Where(e => e.BaslangicTarihi >= DateTime.Now && e.Durum != "Ýptal")
                .OrderBy(e => e.BaslangicTarihi)
                .Take(6)
                .ToListAsync();

            // 2. Aktif Kulüpler (Slider veya liste için)
            var activeClubs = await _context.Clubs
                .Where(c => c.AktifMi)
                .ToListAsync();

            // Kulüpleri ViewBag ile taþýyalým
            ViewBag.Clubs = activeClubs;

            // Etkinlikleri Model olarak gönderelim
            return View(upcomingEvents);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}