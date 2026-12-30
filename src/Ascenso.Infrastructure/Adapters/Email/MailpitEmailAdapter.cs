using System.Globalization;
using Ascenso.Application.Ports;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Ascenso.Infrastructure.Adapters.Email;

/// <summary>
/// Adaptador SMTP hacia Mailpit (puerto 1025, Web UI 8025) para cartas RF-15 y canal OTP RF-20.
/// </summary>
public sealed class MailpitEmailAdapter : IEmailNotificationPort
{
    private readonly EmailOptions _options;

    public MailpitEmailAdapter(IOptions<EmailOptions> options)
    {
        _options = options.Value;
    }

    public Task SendAwardNotificationAsync(
        string toEmail,
        string studentName,
        string programName,
        decimal amountUsd,
        DateTimeOffset deadlineCaracas,
        CancellationToken cancellationToken = default)
    {
        var subject = $"[ASCENSO] Carta de Otorgamiento — {programName}";
        var amountFormatted = amountUsd.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        var deadlineFormatted = deadlineCaracas.ToString("dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture) + " VET";

        var body =
            $"Estimado/a {studentName},\n\n" +
            $"Nos complace informarle que ha recibido una carta formal de otorgamiento para el programa \"{programName}\".\n" +
            $"Monto total aprobado: {amountFormatted}\n" +
            $"Fecha límite de aceptación: {deadlineFormatted}\n\n" +
            $"Ingrese a la plataforma ASCENSO para consultar los términos completos y formalizar su decisión.\n\n" +
            $"Fundación Ascenso — UCAB";

        return SendAsync(toEmail, studentName, subject, body, cancellationToken);
    }

    public Task SendOtpEmailAsync(
        string toEmail,
        string recipientName,
        string otpCode,
        int expiresMinutes,
        CancellationToken cancellationToken = default)
    {
        var subject = "[ASCENSO] Código OTP de Confirmación de Desembolso";
        var body =
            $"Hola {recipientName},\n\n" +
            $"Su código OTP de un solo uso para confirmar el desembolso es:\n\n" +
            $"    {otpCode}\n\n" +
            $"Este código expira en {expiresMinutes} minutos y es estrictamente de un solo uso.\n\n" +
            $"Fundación Ascenso — UCAB";

        return SendAsync(toEmail, recipientName, subject, body, cancellationToken);
    }

    private async Task SendAsync(
        string toEmail,
        string recipientName,
        string subject,
        string plainTextBody,
        CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Fundación Ascenso", _options.From));
        message.To.Add(new MailboxAddress(recipientName, toEmail));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = plainTextBody };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_options.SmtpHost, _options.SmtpPort, SecureSocketOptions.None, cancellationToken);
        await smtp.SendAsync(message, cancellationToken);
        await smtp.DisconnectAsync(quit: true, cancellationToken);
    }
}
