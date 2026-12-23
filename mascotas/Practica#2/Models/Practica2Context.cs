using System.Data.Entity;

namespace Practica_2.Models
{
    public class Practica2Context : DbContext
    {
        public Practica2Context() : base("name=Practica2Context")
        {
            // La base ya existe (script del profesor): EF no debe crearla ni modificarla
            Database.SetInitializer<Practica2Context>(null);
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Peso es decimal(8,2) en la base
            modelBuilder.Entity<Mascota>().Property(m => m.Peso).HasPrecision(8, 2);
        }
    }
}
