using Ascenso.Domain.Auditoria;
using Ascenso.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ascenso.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementación append-only de IRegistroAuditoriaRepository sobre PostgreSQL (RF-35).
/// No invoca SaveChangesAsync por cuenta propia para participar atómicamente en IUnitOfWork.
/// </summary>
public sealed class RegistroAuditoriaRepository : IRegistroAuditoriaRepository
{
    private readonly AppDbContext _dbContext;

    public RegistroAuditoriaRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(RegistroAuditoria registro, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(registro);
        await _dbContext.RegistrosAuditoria.AddAsync(registro, cancellationToken);
    }

    public async Task<IReadOnlyList<RegistroAuditoria>> GetByPostulacionIdAsync(
        Guid postulacionId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.RegistrosAuditoria
            .AsNoTracking()
            .Where(r => r.PostulacionId == postulacionId)
            .OrderBy(r => r.FechaHoraUtc)
            .ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);
    }
}
