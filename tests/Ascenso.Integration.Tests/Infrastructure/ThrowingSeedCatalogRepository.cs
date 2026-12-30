using Ascenso.Domain.Enums;
using Ascenso.Domain.Repositories;
using Ascenso.Domain.SeedReferences;
using Npgsql;

namespace Ascenso.Integration.Tests.Infrastructure;

/// <summary>
/// Doble de infraestructura que simula un fallo no controlado de PostgreSQL con texto sensible
/// (usado para verificar el 500 seguro por HTTP real, CP-I-07).
/// </summary>
public sealed class ThrowingSeedCatalogRepository : ISeedCatalogRepository
{
    public const string SensitiveMessage =
        "28P01: password authentication failed for user \"ascenso\" on table periodos_academicos";

    public Task<PeriodoAcademicoRef?> ObtenerPeriodoActualAsync(CancellationToken cancellationToken = default)
        => throw new PostgresException(
            messageText: SensitiveMessage,
            severity: "FATAL",
            invariantSeverity: "FATAL",
            sqlState: "28P01");

    public Task<UsuarioRef?> ObtenerUsuarioPorCorreoAsync(string correo, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task<UsuarioRef?> ObtenerUsuarioPorIdAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task<IReadOnlyList<UsuarioRef>> ListarUsuariosPorRolAsync(RolUsuario rol, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task<IReadOnlyList<DonanteRef>> ListarDonantesActivosAsync(CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task<IReadOnlyList<UniversidadAliadaRef>> ListarUniversidadesConCarrerasAsync(CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
}
