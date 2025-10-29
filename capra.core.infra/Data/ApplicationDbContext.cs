using Microsoft.EntityFrameworkCore;
using capra.core.domain.Entities;

namespace capra.core.infra.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Adocao> Adocoes { get; set; }
        public DbSet<Animal> Animais { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Raca> Racas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
