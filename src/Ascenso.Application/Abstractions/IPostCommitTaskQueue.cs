namespace Ascenso.Application.Abstractions;

/// <summary>
/// Recolector de acciones post-commit no bloqueantes (ej. envío de correo BecaOtorgada en RF-15-HU-1).
/// Garantiza que ningún fallo de notificación externa revierta una transacción confirmada.
/// </summary>
public interface IPostCommitTaskQueue
{
    void Enqueue(Func<CancellationToken, Task> postCommitAction);
    Task FlushAsync(CancellationToken cancellationToken = default);
    void Clear();
}
