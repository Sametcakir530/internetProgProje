using KulupYonetimSistemi.Models;
using KulupYonetimSistemi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KulupYonetimSistemi.Controllers
{
    public class ClubController : Controller
    {
        private readonly IRepository<Club> _clubRepo;

        public ClubController(IRepository<Club> clubRepo)
        {
            _clubRepo = clubRepo;
        }

        // ==========================================
        // 1. LİSTELEME (Herkes Görebilir)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var clubs = await _clubRepo.GetAllAsync();
            return View(clubs);
        }

        // ==========================================
        // 2. DETAY (Herkes Görebilir)
        // ==========================================
        public async Task<IActionResult> Details(int id)
        {
            var club = await _clubRepo.GetByIdAsync(id);
            if (club == null) return NotFound();
            return View(club);
        }

        // ==========================================
        // 3. EKLEME (Sadece Admin)
        // ==========================================
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(Club club)
        {
            // HATA ÇÖZÜMÜ BURADA:
            // Tarih null değilse VE yılı 1753'ten küçükse bugüne eşitle.
            if (club.KurulusTarihi.HasValue && club.KurulusTarihi.Value.Year < 1753)
            {
                club.KurulusTarihi = DateTime.Now;
            }

            // Yeni eklenen kulüp varsayılan olarak Aktif olsun
            club.AktifMi = true;

            if (ModelState.IsValid)
            {
                await _clubRepo.AddAsync(club);
                return RedirectToAction("Index");
            }
            return View(club);
        }

        // ==========================================
        // 4. DÜZENLEME (Sadece Admin)
        // ==========================================
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var club = await _clubRepo.GetByIdAsync(id);
            if (club == null) return NotFound();
            return View(club);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(Club club)
        {
            // HATA ÇÖZÜMÜ BURADA:
            if (club.KurulusTarihi.HasValue && club.KurulusTarihi.Value.Year < 1753)
            {
                club.KurulusTarihi = DateTime.Now;
            }

            if (ModelState.IsValid)
            {
                _clubRepo.Update(club);
                return RedirectToAction("Index");
            }
            return View(club);
        }

        // ==========================================
        // 5. SİLME (Sadece Admin)
        // ==========================================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var club = await _clubRepo.GetByIdAsync(id);
            if (club != null)
            {
                _clubRepo.Delete(club);
            }
            return RedirectToAction("Index");
        }
    }
}