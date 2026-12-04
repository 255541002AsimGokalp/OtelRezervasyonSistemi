using Microsoft.EntityFrameworkCore;
using OtelRezervasyonSistemi.Entities;

namespace OtelRezervasyonSistemi.DataAccess
{
    public class OtelDbContext : DbContext
    {
        public DbSet<Oda> Odalar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=otel.db");
        }
    }
}