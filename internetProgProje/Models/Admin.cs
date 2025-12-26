using System.ComponentModel.DataAnnotations;

namespace KulupYonetimSistemi.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }
        public DateTime SonGirisTarihi { get; set; }
    }
}