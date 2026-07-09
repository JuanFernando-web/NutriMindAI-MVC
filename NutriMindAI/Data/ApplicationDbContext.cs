using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NutriMindAI.Models;

namespace NutriMindAI.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Alimento> Alimentos { get; set; } = null!;
        public DbSet<PlanAlimenticio> PlanesAlimenticios { get; set; } = null!;
        public DbSet<ComidaPlan> ComidasPlan { get; set; } = null!;
        public DbSet<ConsumoDiario> ConsumosDiarios { get; set; } = null!;
        public DbSet<ConsumoDetalle> ConsumosDetalle { get; set; } = null!;
        public DbSet<Recomendacion> Recomendaciones { get; set; } = null!;
        public DbSet<RegistroPeso> RegistrosPeso { get; set; } = null!;
        public DbSet<AlimentoFavorito> AlimentosFavoritos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PlanAlimenticio>()
                .HasMany(p => p.Comidas)
                .WithOne(c => c.PlanAlimenticio)
                .HasForeignKey(c => c.PlanAlimenticioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ConsumoDiario>()
                .HasMany(c => c.Detalles)
                .WithOne(d => d.ConsumoDiario)
                .HasForeignKey(d => d.ConsumoDiarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ConsumoDetalle>()
                .HasOne(d => d.Alimento)
                .WithMany()
                .HasForeignKey(d => d.AlimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alimento>().Property(a => a.Calorias).HasDefaultValue(0);

            // Alimento personalizado: relación opcional con el usuario creador.
            // Restrict para no borrar en cascada el catálogo si se elimina un usuario.
            builder.Entity<Alimento>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Favoritos: un usuario no puede marcar el mismo alimento dos veces.
            builder.Entity<AlimentoFavorito>()
                .HasIndex(f => new { f.UsuarioId, f.AlimentoId })
                .IsUnique();

            builder.Entity<AlimentoFavorito>()
                .HasOne(f => f.Usuario)
                .WithMany()
                .HasForeignKey(f => f.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<AlimentoFavorito>()
                .HasOne(f => f.Alimento)
                .WithMany()
                .HasForeignKey(f => f.AlimentoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
