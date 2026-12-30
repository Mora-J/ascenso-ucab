using System.Net.Http.Headers;
using Ascenso.Application.Ports;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Ascenso.Infrastructure.Adapters.Storage;

/// <summary>
/// Adaptador de almacenamiento documental para Firebase Storage Emulator (puerto 9199).
/// Implementa subida síncrona, descarga mediada autenticada y limpieza compensatoria.
/// </summary>
public sealed class FirebaseStorageAdapter : IDocumentStoragePort
{
    private readonly HttpClient _httpClient;
    private readonly FirebaseStorageOptions _options;
    private readonly ILogger<FirebaseStorageAdapter> _logger;

    public FirebaseStorageAdapter(
        HttpClient httpClient,
        IOptions<FirebaseStorageOptions> options,
        ILogger<FirebaseStorageAdapter> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        string pathPrefix,
        CancellationToken cancellationToken = default)
    {
        var sanitizedPrefix = pathPrefix.Trim('/');
        var sanitizedFileName = Path.GetFileName(fileName).Replace(' ', '_');
        var objectName = string.IsNullOrEmpty(sanitizedPrefix)
            ? $"{Guid.NewGuid():N}_{sanitizedFileName}"
            : $"{sanitizedPrefix}/{Guid.NewGuid():N}_{sanitizedFileName}";

        var uploadUrl = $"{GetBaseUrl()}/upload/storage/v1/b/{Uri.EscapeDataString(_options.Bucket)}/o?uploadType=media&name={Uri.EscapeDataString(objectName)}";

        using var streamContent = new StreamContent(content);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        using var response = await _httpClient.PostAsync(uploadUrl, streamContent, cancellationToken);
        response.EnsureSuccessStatusCode();

        return objectName;
    }

    public async Task<DocumentDownloadResult> DownloadStreamAsync(
        string storagePath,
        string expectedFileName,
        string expectedContentType,
        CancellationToken cancellationToken = default)
    {
        var downloadUrl = $"{GetBaseUrl()}/v0/b/{Uri.EscapeDataString(_options.Bucket)}/o/{Uri.EscapeDataString(storagePath)}?alt=media";

        using var response = await _httpClient.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var buffer = new MemoryStream();
        await using var remoteStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        await remoteStream.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;

        var contentType = response.Content.Headers.ContentType?.MediaType ?? expectedContentType;
        return new DocumentDownloadResult(buffer, contentType, expectedFileName);
    }

    public async Task DeleteAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(storagePath))
        {
            return;
        }

        try
        {
            var deleteUrl = $"{GetBaseUrl()}/v0/b/{Uri.EscapeDataString(_options.Bucket)}/o/{Uri.EscapeDataString(storagePath)}";
            using var response = await _httpClient.DeleteAsync(deleteUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "No se pudo eliminar el objeto {StoragePath} en Firebase Storage Emulator (HTTP {StatusCode}).",
                    storagePath,
                    (int)response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Error en limpieza compensatoria (best-effort) del objeto {StoragePath} en Firebase Storage Emulator.",
                storagePath);
        }
    }

    private string GetBaseUrl()
    {
        var host = _options.EmulatorHost.Trim().TrimEnd('/');
        return host.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
               host.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            ? host
            : $"http://{host}";
    }
}
