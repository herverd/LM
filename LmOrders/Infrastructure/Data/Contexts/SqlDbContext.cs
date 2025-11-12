using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace LMOrders.Infrastructure.Data.Contexts
{
    public class SqlDbContext : DbContext
    {
        public SqlDbContext(DbContextOptions<SqlDbContext> options) : base(options)
        {
        }

        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração mínima para o EF Core
            modelBuilder.Entity<Pedido>().HasKey(p => p.Id);
            modelBuilder.Entity<Pedido>().Property(p => p.ClienteId).IsRequired();
            modelBuilder.Entity<Pedido>().Property(p => p.Status).HasMaxLength(50);

            base.OnModelCreating(modelBuilder);
        }
    }
}