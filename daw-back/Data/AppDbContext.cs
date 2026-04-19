using daw_back.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace daw_back.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UsuarioAdmin> UsuariosAdmin => Set<UsuarioAdmin>();
        public DbSet<Idioma> Idiomas => Set<Idioma>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<CategoriaTraduccion> CategoriaTraducciones => Set<CategoriaTraduccion>();
        public DbSet<Subcategoria> Subcategorias => Set<Subcategoria>();
        public DbSet<SubcategoriaTraduccion> SubcategoriaTraducciones => Set<SubcategoriaTraduccion>();
        public DbSet<Plato> Platos => Set<Plato>();
        public DbSet<PlatoTraduccion> PlatoTraducciones => Set<PlatoTraduccion>();
        public DbSet<Alergeno> Alergenos => Set<Alergeno>();
        public DbSet<AlergenoPlato> AlergenosPlatos => Set<AlergenoPlato>();
        public DbSet<Zona> Zonas => Set<Zona>();
        public DbSet<ZonaTraduccion> ZonaTraducciones => Set<ZonaTraduccion>();
        public DbSet<ReglasApertura> ReglasApertura => Set<ReglasApertura>();
        public DbSet<Reserva> Reservas => Set<Reserva>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
