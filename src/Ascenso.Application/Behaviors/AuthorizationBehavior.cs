using System.Reflection;
using Ascenso.Application.Abstractions;
using Ascenso.Domain.Exceptions;
using MediatR;

namespace Ascenso.Application.Behaviors;

public sealed class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICurrentUserService _currentUser;

    public AuthorizationBehavior(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var authorizeAttr = typeof(TRequest).GetCustomAttribute<AuthorizeRolesAttribute>();
        if (authorizeAttr is null)
        {
            return await next();
        }

        if (!_currentUser.IsAuthenticated || _currentUser.Role is null)
        {
            throw new ForbiddenException("No cuenta con una sesión autenticada válida para esta operación.");
        }

        if (authorizeAttr.Roles.Count > 0 && !authorizeAttr.Roles.Contains(_currentUser.Role.Value))
        {
            throw new ForbiddenException("No tiene permisos suficientes para ejecutar esta operación.");
        }

        return await next();
    }
}
