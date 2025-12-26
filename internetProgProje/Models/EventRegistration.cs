using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KulupYonetimSistemi.Models
{
    public class EventRegistration
    {
        [Key]
        public int Id { get; set; }

        public int EventId { get; set; }
        public int UserId { get; set; }

        public DateTime KayitTarihi { get; set; }
        public string? OnayDurumu { get; set; } // Bu String olmalı
        public bool KatilimDurumu { get; set; } // Bu Bool olmalı
        // --- İlişkiler (Navigation Properties) ---
        [ForeignKey("EventId")]
        public Event? Event { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}