using Ascenso.Application.Ports;
using Ascenso.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Ascenso.Infrastructure.Adapters.Otp;

/// <summary>
/// Adaptador OTP simulable del Nivel A (ADR-03): envía el código vía Mailpit (IEmailNotificationPort)
/// para verificación en vivo durante la Demo E2E sin exponer códigos en logs.
/// </summary>
public sealed class SimulatedOtpDeliveryAdapter : IOtpDeliveryPort
{
    private readonly IEmailNotificationPort _emailPort;
    private readonly IClock _clock;
    private readonly ILogger<SimulatedOtpDeliveryAdapter> _logger;

    public SimulatedOtpDeliveryAdapter(
        IEmailNotificationPort emailPort,
        IClock clock,
        ILogger<SimulatedOtpDeliveryAdapter> logger)
    {
        _emailPort = emailPort;
        _clock = clock;
        _logger = logger;
    }

    public async Task DeliverOtpAsync(
        string toEmail,
        string userName,
        string otpCode,
        Guid cuotaId,
        DateTimeOffset expiresAtUtc,
        CancellationToken cancellationToken = default)
    {
        var remainingMinutes = Math.Max(1, (int)Math.Ceiling((expiresAtUtc - _clock.UtcNow).TotalMinutes));

        await _emailPort.SendOtpEmailAsync(
            toEmail,
            userName,
            otpCode,
            remainingMinutes,
            cancellationToken);

        _logger.LogInformation(
            "Código OTP de desembolso entregado al canal Mailpit para CuotaId={CuotaId} (expiraUtc={ExpiresAtUtc}).",
            cuotaId,
            expiresAtUtc);
    }
}
