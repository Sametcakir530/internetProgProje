using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KulupYonetimSistemi.Models
{
    // 1. Kullanıcı Tablosu
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AdSoyad { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string Sifre { get; set; } // Demo için düz metin
        public string Rol { get; set; } = "Ogrenci"; // Admin, Ogrenci
    }

   
}