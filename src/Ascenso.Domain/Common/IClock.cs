namespace Ascenso.Domain.Common;

/// <summary>
/// Reloj determinista de la plataforma ASCENSO (ADR-06).
/// Persistencia siempre en UTC; evaluación/visualización de fechas oficiales en America/Caracas (UTC-4).
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
    DateTimeOffset NowCaracas { get; }
}
