using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;

namespace Ascenso.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<DonanteRef> Donantes => Set<DonanteRef>();
    public DbSet<UniversidadAliadaRef> UniversidadesAliadas => Set<UniversidadAliadaRef>();
    public DbSet<CarreraElegibleRef> CarrerasElegibles => Set<CarreraElegibleRef>();
    public DbSet<UsuarioRef> Usuarios => Set<UsuarioRef>();
    public DbSet<PeriodoAcademicoRef> PeriodosAcademicos => Set<PeriodoAcademicoRef>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
