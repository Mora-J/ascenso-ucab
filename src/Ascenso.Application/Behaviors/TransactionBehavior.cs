using Ascenso.Application.Abstractions;
using MediatR;

namespace Ascenso.Application.Behaviors;

/// <summary>
/// Envuelve automáticamente todo ICommand / ICommand&lt;T&gt; en una transacción IUnitOfWork
/// y ejecuta acciones post-commit no bloqueantes únicamente tras un CommitAsync exitoso.
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPostCommitTaskQueue _postCommitTasks;

    public TransactionBehavior(IUnitOfWork unitOfWork, IPostCommitTaskQueue postCommitTasks)
    {
        _unitOfWork = unitOfWork;
        _postCommitTasks = postCommitTasks;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!IsCommand(typeof(TRequest)))
        {
            return await next();
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var response = await next();
            await _unitOfWork.CommitAsync(cancellationToken);
            await _postCommitTasks.FlushAsync(cancellationToken);
            return response;
        }
        catch
        {
            _postCommitTasks.Clear();
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static bool IsCommand(Type requestType)
    {
        if (typeof(ICommand).IsAssignableFrom(requestType))
        {
            return true;
        }

        return requestType.GetInterfaces()
            .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommand<>));
    }
}
