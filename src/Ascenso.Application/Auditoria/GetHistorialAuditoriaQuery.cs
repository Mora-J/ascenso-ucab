using Ascenso.Application.Abstractions;
using Ascenso.Domain.Enums;
using Ascenso.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Ascenso.Application.Auditoria;

[AuthorizeRoles(RolUsuario.CoordinadorDePrograma, RolUsuario.DireccionFundacion)]
public sealed record GetHistorialAuditoriaQuery(Guid PostulacionId) : IQuery<HistorialAuditoriaDto>;

public sealed class GetHistorialAuditoriaQueryValidator : AbstractValidator<GetHistorialAuditoriaQuery>
{
    public GetHistorialAuditoriaQueryValidator()
    {
        RuleFor(x => x.PostulacionId)
            .NotEmpty()
            .WithMessage("El identificador de la postulación es obligatorio y debe ser un UUID válido.");
    }
}

public sealed class GetHistorialAuditoriaQueryHandler
    : IRequestHandler<GetHistorialAuditoriaQuery, HistorialAuditoriaDto>
{
    private readonly IRegistroAuditoriaRepository _auditoriaRepository;

    public GetHistorialAuditoriaQueryHandler(IRegistroAuditoriaRepository auditoriaRepository)
    {
        _auditoriaRepository = auditoriaRepository;
    }

    public async Task<HistorialAuditoriaDto> Handle(
        GetHistorialAuditoriaQuery request,
        CancellationToken cancellationToken)
    {
        var registros = await _auditoriaRepository.GetByPostulacionIdAsync(
            request.PostulacionId,
            cancellationToken);

        var items = registros
            .Select(r => new RegistroAuditoriaDto(
                r.Id,
                r.PostulacionId,
                r.BecaId,
                r.EstudianteId,
                r.PeriodoAcademicoId,
                r.TipoDecision.ToString(),
                r.EstadoAnterior,
                r.EstadoNuevo,
                r.ActorId,
                r.ActorTipo.ToString(),
                r.ActorEtiqueta,
                r.FechaHoraUtc,
                r.Justificacion.Texto))
            .ToList();

        return new HistorialAuditoriaDto(
            request.PostulacionId,
            Inmutable: true,
            items);
    }
}
