namespace Ascenso.Domain.Enums;

/// <summary>
/// Tipos de actor responsables de un evento de auditoría en el Nivel A (RF-35-HU-1, DDD Sección 5.2).
/// </summary>
public enum TipoActorAuditoria
{
    CoordinadorDePrograma = 1,
    Postulante = 2,
    SistemaVencimientoAutomatico = 3
}
