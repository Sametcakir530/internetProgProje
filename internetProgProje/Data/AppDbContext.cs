using KulupYonetimSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace KulupYonetimSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Club> Clubs { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }

        public DbSet<Admin> Admins { get; set; }
    }
}