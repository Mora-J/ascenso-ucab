namespace Ascenso.Application.Auditoria;

public sealed record RegistroAuditoriaDto(
    Guid Id,
    Guid PostulacionId,
    Guid? BecaId,
    Guid EstudianteId,
    Guid PeriodoAcademicoId,
    string TipoDecision,
    string EstadoAnterior,
    string EstadoNuevo,
    Guid? ActorId,
    string ActorTipo,
    string ActorEtiqueta,
    DateTimeOffset FechaHoraUtc,
    string Justificacion);

public sealed record HistorialAuditoriaDto(
    Guid PostulacionId,
    bool Inmutable,
    IReadOnlyList<RegistroAuditoriaDto> Registros);
