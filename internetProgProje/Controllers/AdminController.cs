using KulupYonetimSistemi.Data;
using KulupYonetimSistemi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KulupYonetimSistemi.Controllers
{
    // Güvenlik: Sadece Admin rolündekiler erişebilir
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. DASHBOARD (Panel Ana Sayfası)
        // ==========================================
        public IActionResult Index()
        {
            // İstatistikler
            ViewBag.TotalClubs = _context.Clubs.Count();
            ViewBag.TotalEvents = _context.Events.Count();
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.PendingApprovals = _context.EventRegistrations.Count(r => r.OnayDurumu == "Beklemede");

            return View();
        }

        // ==========================================
        // 2. KULÜP YÖNETİMİ
        // ==========================================
        public async Task<IActionResult> ManageClubs(string search, string status)
        {
            var query = _context.Clubs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Ad.Contains(search));

            if (!string.IsNullOrEmpty(status))
            {
                bool isActive = status == "1";
                query = query.Where(c => c.AktifMi == isActive);
            }

            return View(await query.ToListAsync());
        }

        // Kulüp Aktif/Pasif Yapma (Soft Delete)
        public async Task<IActionResult> ToggleClubStatus(int id)
        {
            var club = await _context.Clubs.FindAsync(id);
            if (club != null)
            {
                club.AktifMi = !club.AktifMi;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("ManageClubs");
        }

        // ==========================================
        // 3. ETKİNLİK YÖNETİMİ
        // ==========================================
        public async Task<IActionResult> ManageEvents(int? clubId, string status)
        {
            var query = _context.Events
                .Include(e => e.Club)
                .Include(e => e.EventRegistrations)
                .AsQueryable();

            // Filtreler
            if (clubId.HasValue && clubId > 0)
                query = query.Where(e => e.ClubId == clubId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Durum == status);

            // Dropdown için veriler
            ViewBag.Clubs = await _context.Clubs.ToListAsync();

            return View(await query.OrderByDescending(e => e.BaslangicTarihi).ToListAsync());
        }

        // ==========================================
        // 4. AJAX İŞLEMLERİ (KATILIMCI YÖNETİMİ)
        // ==========================================

        // A. Modal İçeriğini Getiren Metot
        public async Task<IActionResult> GetParticipants(int eventId)
        {
            var registrations = await _context.EventRegistrations
                .Include(r => r.User)
                .Where(r => r.EventId == eventId)
                .OrderByDescending(r => r.KayitTarihi)
                .ToListAsync();

            // Veriyi Partial View içine koyup HTML olarak döndürür
            return PartialView("_ParticipantsPartial", registrations);
        }

        // B. Onay Durumu Güncelleme (Beklemede -> Onaylı / Reddedildi)
        [HttpPost]
        public async Task<IActionResult> ChangeStatusAjax(int id, string newStatus)
        {
            var reg = await _context.EventRegistrations.FindAsync(id);
            if (reg != null)
            {
                reg.OnayDurumu = newStatus;
                await _context.SaveChangesAsync();

                // Başarılı olduğunda JSON dönüyoruz
                return Json(new { success = true, message = "Durum güncellendi: " + newStatus });
            }
            return Json(new { success = false, message = "Kayıt bulunamadı." });
        }

        // C. Yoklama/Katılım Durumu Değiştirme
        // Öğrenci Geldi mi Gelmedi mi? (True <-> False Geçişi)
        [HttpPost]
        public async Task<IActionResult> ToggleAttendanceAjax(int id)
        {
            var reg = await _context.EventRegistrations.FindAsync(id);
            if (reg != null)
            {
                // Mevcut durumu tersine çevir (True ise False, False ise True yap)
                reg.KatilimDurumu = !reg.KatilimDurumu;
                await _context.SaveChangesAsync();

                return Json(new { success = true, isPresent = reg.KatilimDurumu });
            }
            return Json(new { success = false, message = "Kayıt bulunamadı." });
        }

        // ==========================================
        // 5. YOKLAMA LİSTESİ (RAPORLAMA SAYFASI)
        // ==========================================
        public async Task<IActionResult> AttendanceList(int? eventId)
        {
            // 1. Dropdown için tüm etkinlikleri getir
            ViewBag.Events = await _context.Events.OrderByDescending(e => e.BaslangicTarihi).ToListAsync();

            // 2. Kayıtları getir (Kullanıcı ve Etkinlik bilgileriyle beraber)
            var query = _context.EventRegistrations
                .Include(r => r.Event)
                .Include(r => r.User)
                .AsQueryable();

            // 3. Eğer bir etkinlik seçildiyse filtrele
            if (eventId.HasValue && eventId > 0)
            {
                query = query.Where(r => r.EventId == eventId);
            }

            // 4. Listeyi Tarihe göre sırala
            var result = await query.OrderByDescending(r => r.KayitTarihi).ToListAsync();

            return View(result);
        }
    }
}