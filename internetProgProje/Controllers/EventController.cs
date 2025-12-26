using KulupYonetimSistemi.Data;
using KulupYonetimSistemi.Models;
using KulupYonetimSistemi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KulupYonetimSistemi.Controllers
{
    public class EventController : Controller
    {
        private readonly IRepository<Event> _eventRepo;
        private readonly IRepository<EventRegistration> _registrationRepo;
        private readonly AppDbContext _context;

        public EventController(IRepository<Event> eventRepo, IRepository<EventRegistration> registrationRepo, AppDbContext context)
        {
            _eventRepo = eventRepo;
            _registrationRepo = registrationRepo;
            _context = context;
        }

        // =============================================================
        // 1. LİSTELEME (HERKES GÖREBİLİR)
        // =============================================================
        public async Task<IActionResult> Index()
        {
            ViewBag.Clubs = await _context.Clubs.ToListAsync();

            var events = await _context.Events
                                       .Include(e => e.Club)
                                       .Include(e => e.EventRegistrations) // Doluluk oranı için gerekli
                                       .OrderBy(e => e.BaslangicTarihi)
                                       .ToListAsync();
            return View(events);
        }

        // =============================================================
        // 2. FİLTRELEME (AJAX - HERKES KULLANABİLİR)
        // =============================================================
        public async Task<IActionResult> FilterEvents(string searchText, int? clubId)
        {
            var query = _context.Events
                                .Include(e => e.Club)
                                .Include(e => e.EventRegistrations)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(e => e.Baslik.ToLower().Contains(searchText.ToLower()) ||
                                         e.Aciklama.ToLower().Contains(searchText.ToLower()));
            }

            if (clubId.HasValue && clubId.Value > 0)
            {
                query = query.Where(e => e.ClubId == clubId.Value);
            }

            var result = await query.OrderBy(e => e.BaslangicTarihi).ToListAsync();
            return PartialView("_EventListPartial", result);
        }

        // =============================================================
        // 3. DETAY (HERKES GÖREBİLİR)
        // =============================================================
        public async Task<IActionResult> Details(int id)
        {
            var evt = await _context.Events
                                    .Include(e => e.Club)
                                    .FirstOrDefaultAsync(e => e.Id == id);
            if (evt == null) return NotFound();
            return View(evt);
        }

        // =============================================================
        // 4. EKLEME (SADECE ADMIN)
        // =============================================================
        [Authorize(Roles = "Admin")] // Güvenlik: Sadece Admin
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Sadece AKTİF olan kulüpleri dropdown'a dolduruyoruz
            var activeClubs = await _context.Clubs.Where(c => c.AktifMi).ToListAsync();
            ViewBag.ClubId = new SelectList(activeClubs, "Id", "Ad");
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(Event model)
        {
            // Tarih Mantık Kontrolü
            if (model.BaslangicTarihi.HasValue && model.BitisTarihi.HasValue)
            {
                if (model.BitisTarihi < model.BaslangicTarihi)
                {
                    ModelState.AddModelError("BitisTarihi", "Bitiş tarihi, başlangıç tarihinden önce olamaz.");
                }
            }

            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(model.Durum)) model.Durum = "Planlandı";

                await _eventRepo.AddAsync(model);
                return RedirectToAction("Index");
            }

            var activeClubs = await _context.Clubs.Where(c => c.AktifMi).ToListAsync();
            ViewBag.ClubId = new SelectList(activeClubs, "Id", "Ad", model.ClubId);

            return View(model);
        }

        // =============================================================
        // 5. DÜZENLEME (SADECE ADMIN)
        // =============================================================
        [Authorize(Roles = "Admin")] // Güvenlik: Sadece Admin
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var val = await _eventRepo.GetByIdAsync(id);
            if (val == null) return NotFound();

            // Tüm kulüpleri getir (Aktif/Pasif fark etmeksizin düzenleme yapılabilmeli)
            ViewBag.Clubs = new SelectList(_context.Clubs, "Id", "Ad", val.ClubId);
            return View(val);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(Event model)
        {
            // Tarih Mantık Kontrolü (Edit işleminde de olmalı)
            if (model.BaslangicTarihi.HasValue && model.BitisTarihi.HasValue)
            {
                if (model.BitisTarihi < model.BaslangicTarihi)
                {
                    ModelState.AddModelError("BitisTarihi", "Bitiş tarihi, başlangıç tarihinden önce olamaz.");
                }
            }

            if (ModelState.IsValid)
            {
                _eventRepo.Update(model);
                return RedirectToAction("Index");
            }

            // Hata varsa Dropdown'ı tekrar doldur
            ViewBag.Clubs = new SelectList(_context.Clubs, "Id", "Ad", model.ClubId);
            return View(model);
        }

        // =============================================================
        // 6. SİLME (SADECE ADMIN)
        // =============================================================
        [Authorize(Roles = "Admin")] // Güvenlik: Sadece Admin
        public async Task<IActionResult> Delete(int id)
        {
            var val = await _eventRepo.GetByIdAsync(id);
            if (val != null)
            {
                _eventRepo.Delete(val);
            }
            return RedirectToAction("Index");
        }

        // =============================================================
        // 7. ETKİNLİĞE KATIL (AJAX - SADECE ÖĞRENCİ)
        // =============================================================
        [HttpPost]
        public async Task<IActionResult> JoinEvent(int eventId)
        {
            // 1. Giriş Kontrolü
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Lütfen önce giriş yapınız." });

            // 2. Rol Kontrolü
            if (!User.IsInRole("Ogrenci"))
            {
                return Json(new { success = false, message = "Sadece öğrenciler etkinliklere katılabilir. Yönetici girişi ile kayıt olunamaz." });
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // 3. Mükerrer Kayıt Kontrolü
            if (await _context.EventRegistrations.AnyAsync(r => r.EventId == eventId && r.UserId == userId))
                return Json(new { success = false, message = "Zaten kayıtlısınız." });

            // 4. Kontenjan Kontrolü
            var evt = await _eventRepo.GetByIdAsync(eventId);
            var count = await _context.EventRegistrations.CountAsync(r => r.EventId == eventId);

            if (count >= evt.Kontenjan)
                return Json(new { success = false, message = "Kontenjan dolmuş." });

            // 5. Kayıt İşlemi
            await _registrationRepo.AddAsync(new EventRegistration
            {
                EventId = eventId,
                UserId = userId,
                KayitTarihi = DateTime.Now,
                OnayDurumu = "Beklemede",
                KatilimDurumu = false
            });

            return Json(new { success = true, message = "Kayıt Başarılı! Onay bekleniyor." });
        }

        // =============================================================
        // 8. PROFİLİM (GİRİŞ YAPMIŞ HERHANGİ BİR KULLANICI)
        // =============================================================
        [Authorize]
        public async Task<IActionResult> MyEvents()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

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