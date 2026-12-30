namespace Ascenso.Application.Ports;

public sealed record DocumentDownloadResult(Stream Content, string ContentType, string FileName);

/// <summary>
/// Puerto externo de almacenamiento documental (RF-03 / RF-08 — Firebase Storage Emulator / Cloud).
/// Nunca expone URLs públicas directas; toda descarga es mediada por backend.
/// </summary>
public interface IDocumentStoragePort
{
    Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        string pathPrefix,
        CancellationToken cancellationToken = default);

    Task<DocumentDownloadResult> DownloadStreamAsync(
        string storagePath,
        string expectedFileName,
        string expectedContentType,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string storagePath, CancellationToken cancellationToken = default);
}
