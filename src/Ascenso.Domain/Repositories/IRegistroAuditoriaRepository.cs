using Ascenso.Domain.Auditoria;

namespace Ascenso.Domain.Repositories;

/// <summary>
/// Repositorio estrictamente append-only para registros de auditoría (RF-35-HU-3).
/// Prohibido definir métodos de actualización o eliminación.
/// </summary>
public interface IRegistroAuditoriaRepository
{
    Task AddAsync(RegistroAuditoria registro, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RegistroAuditoria>> GetByPostulacionIdAsync(
        Guid postulacionId,
        CancellationToken cancellationToken = default);
}
