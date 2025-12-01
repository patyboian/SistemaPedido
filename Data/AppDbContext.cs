using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Models;

namespace SistemaPedidos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Produto> Produto => Set<Produto>();
        public DbSet<Ordem> Ordem => Set<Ordem>();
        public DbSet<OrdemItem> OrdemItems => Set<OrdemItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ordem>()
                .HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.IdOrdem)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}