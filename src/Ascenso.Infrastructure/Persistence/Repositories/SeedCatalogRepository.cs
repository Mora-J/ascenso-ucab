using Ascenso.Domain.Enums;
using Ascenso.Domain.Repositories;
using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;

namespace Ascenso.Infrastructure.Persistence.Repositories;

public sealed class SeedCatalogRepository : ISeedCatalogRepository
{
    private readonly AppDbContext _dbContext;

    public SeedCatalogRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UsuarioRef?> ObtenerUsuarioPorCorreoAsync(
        string correo,
        CancellationToken cancellationToken = default)
    {
        var normalized = correo.Trim().ToLowerInvariant();
        return _dbContext.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == normalized, cancellationToken);
    }

    public Task<UsuarioRef?> ObtenerUsuarioPorIdAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
        => _dbContext.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == usuarioId, cancellationToken);

    public async Task<IReadOnlyList<UsuarioRef>> ListarUsuariosPorRolAsync(
        RolUsuario rol,
        CancellationToken cancellationToken = default)
        => await _dbContext.Usuarios
            .AsNoTracking()
            .Where(u => u.Rol == rol)
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DonanteRef>> ListarDonantesActivosAsync(
        CancellationToken cancellationToken = default)
        => await _dbContext.Donantes
            .AsNoTracking()
            .Where(d => d.Activo)
            .OrderBy(d => d.Nombre)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UniversidadAliadaRef>> ListarUniversidadesConCarrerasAsync(
        CancellationToken cancellationToken = default)
        => await _dbContext.UniversidadesAliadas
            .AsNoTracking()
            .Include(u => u.Carreras.OrderBy(c => c.Nombre))
            .Where(u => u.ConvenioActivo)
            .OrderBy(u => u.Nombre)
            .ToListAsync(cancellationToken);

    public Task<PeriodoAcademicoRef?> ObtenerPeriodoActualAsync(
        CancellationToken cancellationToken = default)
        => _dbContext.PeriodosAcademicos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.EsActual, cancellationToken);
}
