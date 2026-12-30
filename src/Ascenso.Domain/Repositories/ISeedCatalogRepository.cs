using Ascenso.Domain.Enums;
using Ascenso.Domain.SeedReferences;

namespace Ascenso.Domain.Repositories;

/// <summary>
/// Repositorio de solo lectura para los catálogos precargados del Nivel A (RF-13, RF-14, RF-37, RF-38).
/// No expone operaciones CRUD por recorte oficial del Nivel A.
/// </summary>
public interface ISeedCatalogRepository
{
    Task<UsuarioRef?> ObtenerUsuarioPorCorreoAsync(string correo, CancellationToken cancellationToken = default);
    Task<UsuarioRef?> ObtenerUsuarioPorIdAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsuarioRef>> ListarUsuariosPorRolAsync(RolUsuario rol, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DonanteRef>> ListarDonantesActivosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UniversidadAliadaRef>> ListarUniversidadesConCarrerasAsync(CancellationToken cancellationToken = default);
    Task<PeriodoAcademicoRef?> ObtenerPeriodoActualAsync(CancellationToken cancellationToken = default);
}
