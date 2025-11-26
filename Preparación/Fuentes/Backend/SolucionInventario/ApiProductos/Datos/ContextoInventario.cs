using Microsoft.EntityFrameworkCore;
using ModelosCompartidos;

namespace ApiProductos.Datos
{
    public class ContextoInventario : DbContext
    {
        public ContextoInventario(DbContextOptions<ContextoInventario> options) : base(options) { }
        public DbSet<Producto> Productos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Producto>().ToTable("Productos");
        }
    }
}
