using Microsoft.EntityFrameworkCore; // Librería base de Entity Framework
using ModelosCompartidos; // Para reconocer la clase 'Transaccion'

namespace ApiTransacciones.Datos
{
    // Heredamos de DbContext para tener superpoderes de base de datos
    public class ContextoTransacciones : DbContext
    {
        // El constructor recibe las opciones (como la cadena de conexión) y las pasa al padre
        public ContextoTransacciones(DbContextOptions<ContextoTransacciones> options) : base(options) { }

        // Esto representa tu tabla en SQL. 
        // Cada vez que uses '_contexto.Transacciones', estarás tocando la tabla real.
        public DbSet<Transaccion> Transacciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aseguramos que el nombre de la tabla en SQL sea "Transacciones"
            modelBuilder.Entity<Transaccion>().ToTable("Transacciones");
        }
    }
}