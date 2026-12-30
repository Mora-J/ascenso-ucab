using Ascenso.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace Ascenso.Application.Behaviors;

public sealed class PostCommitTaskQueue : IPostCommitTaskQueue
{
    private readonly List<Func<CancellationToken, Task>> _actions = [];
    private readonly ILogger<PostCommitTaskQueue> _logger;

    public PostCommitTaskQueue(ILogger<PostCommitTaskQueue> logger)
    {
        _logger = logger;
    }

    public void Enqueue(Func<CancellationToken, Task> postCommitAction)
    {
        ArgumentNullException.ThrowIfNull(postCommitAction);
        _actions.Add(postCommitAction);
    }

    public async Task FlushAsync(CancellationToken cancellationToken = default)
    {
        var pending = _actions.ToArray();
        _actions.Clear();

        foreach (var action in pending)
        {
            try
            {
                await action(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Error no bloqueante al ejecutar una acción post-commit. La transacción principal permanece confirmada.");
            }
        }
    }

    public void Clear() => _actions.Clear();
}
