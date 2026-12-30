using Ascenso.Application.Abstractions;
using Ascenso.Domain.Enums;
using Ascenso.Domain.Repositories;
using MediatR;

namespace Ascenso.Application.Catalogos;

public sealed record DonanteSemillaDto(Guid Id, string Nombre, bool Activo);

public sealed record CarreraElegibleSemillaDto(
    Guid Id,
    Guid UniversidadId,
    string Nombre,
    decimal MatriculaReferenciaPeriodo);

public sealed record UniversidadAliadaSemillaDto(
    Guid Id,
    string Nombre,
    bool ConvenioActivo,
    IReadOnlyList<CarreraElegibleSemillaDto> Carreras);

public sealed record PeriodoAcademicoSemillaDto(
    Guid Id,
    string Codigo,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    bool EsActual);

public sealed record EvaluadorSemillaDto(Guid Id, string NombreCompleto, string Correo);

public sealed record CatalogosSemillaDto(
    PeriodoAcademicoSemillaDto? PeriodoActual,
    IReadOnlyList<DonanteSemillaDto> Donantes,
    IReadOnlyList<UniversidadAliadaSemillaDto> Universidades,
    IReadOnlyList<EvaluadorSemillaDto>? Evaluadores);

[AuthorizeRoles]
public sealed record GetCatalogosSemillaQuery : IQuery<CatalogosSemillaDto>;

public sealed class GetCatalogosSemillaQueryHandler
    : IRequestHandler<GetCatalogosSemillaQuery, CatalogosSemillaDto>
{
    private readonly ISeedCatalogRepository _seedCatalogRepository;
    private readonly ICurrentUserService _currentUser;

    public GetCatalogosSemillaQueryHandler(
        ISeedCatalogRepository seedCatalogRepository,
        ICurrentUserService currentUser)
    {
        _seedCatalogRepository = seedCatalogRepository;
        _currentUser = currentUser;
    }

    public async Task<CatalogosSemillaDto> Handle(
        GetCatalogosSemillaQuery request,
        CancellationToken cancellationToken)
    {
        var periodo = await _seedCatalogRepository.ObtenerPeriodoActualAsync(cancellationToken);
        var donantes = await _seedCatalogRepository.ListarDonantesActivosAsync(cancellationToken);
        var universidades = await _seedCatalogRepository.ListarUniversidadesConCarrerasAsync(cancellationToken);

        IReadOnlyList<EvaluadorSemillaDto>? evaluadores = null;
        if (_currentUser.Role == RolUsuario.CoordinadorDePrograma)
        {
            var usuariosEval = await _seedCatalogRepository.ListarUsuariosPorRolAsync(
                RolUsuario.Evaluador,
                cancellationToken);
            evaluadores = usuariosEval
                .Select(e => new EvaluadorSemillaDto(e.Id, e.NombreCompleto, e.Correo))
                .ToList();
        }

        return new CatalogosSemillaDto(
            periodo is null
                ? null
                : new PeriodoAcademicoSemillaDto(
                    periodo.Id,
                    periodo.Codigo,
                    periodo.FechaInicio,
                    periodo.FechaFin,
                    periodo.EsActual),
            donantes.Select(d => new DonanteSemillaDto(d.Id, d.Nombre, d.Activo)).ToList(),
            universidades.Select(u => new UniversidadAliadaSemillaDto(
                u.Id,
                u.Nombre,
                u.ConvenioActivo,
                u.Carreras.Select(c => new CarreraElegibleSemillaDto(
                    c.Id,
                    c.UniversidadId,
                    c.Nombre,
                    c.MatriculaReferenciaPeriodo)).ToList())).ToList(),
            evaluadores);
    }
}
