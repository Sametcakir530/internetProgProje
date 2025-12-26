using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KulupYonetimSistemi.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        public int ClubId { get; set; }

        [Required]
        public string Baslik { get; set; }

        public string? Aciklama { get; set; }

        // Tarihler nullable (?) yapıldı ki ToString hatası vermesin
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }

        public int Kontenjan { get; set; }
        public string? Konum { get; set; }
        public string? Durum { get; set; }

        // --- İLİŞKİLER (Navigation Properties) ---

        // 1. Bir etkinliğin bir Kulübü vardır
        [ForeignKey("ClubId")]
        public Club? Club { get; set; }

        // 2. HATA ÇÖZÜMÜ BURADA:
        // Bir etkinliğin birden fazla kaydı olabilir.
        // Bu satır eksik olduğu için hata alıyordun.
        public ICollection<EventRegistration>? EventRegistrations { get; set; }
    }
}