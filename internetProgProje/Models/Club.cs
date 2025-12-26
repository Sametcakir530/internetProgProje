using System.ComponentModel.DataAnnotations;

namespace KulupYonetimSistemi.Models
{
    public class Club
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public string? Aciklama { get; set; }

        // --- HATA BURADAYDI ---
        // Eskisi: public DateTime KurulusTarihi { get; set; }
        // Yenisi (Soru işareti eklendi):
        public DateTime? KurulusTarihi { get; set; }

        public bool AktifMi { get; set; }
    }
}