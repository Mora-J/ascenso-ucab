using Ascenso.Application.Abstractions;
using Ascenso.Domain.Exceptions;
using Ascenso.Domain.Repositories;
using MediatR;

namespace Ascenso.Application.Auth;

[AuthorizeRoles]
public sealed record GetMeQuery : IQuery<AuthUserDto>;

public sealed class GetMeQueryHandler : IRequestHandler<GetMeQuery, AuthUserDto>
{
    private readonly ICurrentUserService _currentUser;
    private readonly ISeedCatalogRepository _seedCatalogRepository;

    public GetMeQueryHandler(
        ICurrentUserService currentUser,
        ISeedCatalogRepository seedCatalogRepository)
    {
        _currentUser = currentUser;
        _seedCatalogRepository = seedCatalogRepository;
    }

    public async Task<AuthUserDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue)
        {
            throw new ForbiddenException("No se pudo identificar al usuario autenticado.");
        }

        var usuario = await _seedCatalogRepository.ObtenerUsuarioPorIdAsync(
            _currentUser.UserId.Value,
            cancellationToken);

        if (usuario is null)
        {
            throw new NotFoundException("El usuario autenticado no existe en el catálogo semilla.");
        }

        return new AuthUserDto(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Correo,
            usuario.Rol.ToString());
    }
}
