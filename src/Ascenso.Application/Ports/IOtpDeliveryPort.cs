namespace Ascenso.Application.Ports;

/// <summary>
/// Puerto externo de entrega de códigos OTP exclusivamente para confirmación de desembolsos (RF-20).
/// </summary>
public interface IOtpDeliveryPort
{
    Task DeliverOtpAsync(
        string toEmail,
        string userName,
        string otpCode,
        Guid cuotaId,
        DateTimeOffset expiresAtUtc,
        CancellationToken cancellationToken = default);
}
