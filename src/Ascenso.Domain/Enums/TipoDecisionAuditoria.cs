namespace Ascenso.Domain.Enums;

/// <summary>
/// Tipos oficiales de decisión auditables en el Nivel A (RF-35-HU-1, DDD Sección 5.2).
/// Prohibidos los eventos del Nivel B (Suspension, Revocacion, Renovacion).
/// </summary>
public enum TipoDecisionAuditoria
{
    Otorgamiento = 1,
    RechazoNoSeleccion = 2,
    AceptacionOferta = 3,
    RechazoOferta = 4,
    VencimientoAutomatico = 5
}
