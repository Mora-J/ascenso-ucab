using System.Diagnostics;
using Ascenso.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Ascenso.Application.Behaviors;

/// <summary>
/// AOP LoggingBehavior: registra nombre de operación, duración, UserId y rol.
/// Nunca registra payloads con contraseñas, códigos OTP ni datos socioeconómicos.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    private readonly ICurrentUserService _currentUser;

    public LoggingBehavior(
        ILogger<LoggingBehavior<TRequest, TResponse>> logger,
        ICurrentUserService currentUser)
    {
        _logger = logger;
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();

        _logger.LogInformation(
            "Iniciando {RequestName} | UserId={UserId} | Role={Role}",
            requestName,
            _currentUser.UserId,
            _currentUser.Role);

        try
        {
            var response = await next();
            sw.Stop();

            _logger.LogInformation(
                "Completado {RequestName} en {ElapsedMs}ms | UserId={UserId} | Role={Role}",
                requestName,
                sw.ElapsedMilliseconds,
                _currentUser.UserId,
                _currentUser.Role);

            return response;
        }
        catch (Exception)
        {
            sw.Stop();
            _logger.LogWarning(
                "Falló {RequestName} tras {ElapsedMs}ms | UserId={UserId} | Role={Role}",
                requestName,
                sw.ElapsedMilliseconds,
                _currentUser.UserId,
                _currentUser.Role);
            throw;
        }
    }
}
