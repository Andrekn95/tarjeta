using Microsoft.EntityFrameworkCore;
using TarjetaModel = TarjetaApi.Models.Tarjeta;

namespace TarjetaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TarjetaModel> Tarjetas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TarjetaModel>().HasIndex(t => t.NumeroTarjeta).IsUnique(false);
        }
    }
}
