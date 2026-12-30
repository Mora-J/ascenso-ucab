namespace Ascenso.Application.Ports;

/// <summary>
/// Puerto externo de correo electrónico (RF-15 post-commit no bloqueante y canal OTP RF-20 — Mailpit).
/// </summary>
public interface IEmailNotificationPort
{
    Task SendAwardNotificationAsync(
        string toEmail,
        string studentName,
        string programName,
        decimal amountUsd,
        DateTimeOffset deadlineCaracas,
        CancellationToken cancellationToken = default);

    Task SendOtpEmailAsync(
        string toEmail,
        string recipientName,
        string otpCode,
        int expiresMinutes,
        CancellationToken cancellationToken = default);
}
