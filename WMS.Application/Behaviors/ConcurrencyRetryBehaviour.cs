using Mediator;
using Microsoft.Extensions.Logging;
using WMS.Application.common.Abstraction;
using WMS.Application.common.Exceptions;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;

namespace WMS.Application.Behaviors
{
    public class ConcurrencyRetryBehaviour<TMessage, TResponse>(
        IUnitOfWork unitOfWork,
        ILogger<ConcurrencyRetryBehaviour<TMessage,TResponse>> logger)
        : IPipelineBehavior<TMessage, TResponse>
        where TMessage : IMessage
        where TResponse : Result, IValidationFailureFactory<TResponse>
    {
        private const int MaxAttempts = 3;
        public async ValueTask<TResponse> Handle(
            TMessage message,
            MessageHandlerDelegate<TMessage, TResponse> next,
            CancellationToken cancellationToken)
        {

            int attempt = 1;
            while(true)
            {
                try
                {
                    return await next(message, cancellationToken);
                }
                catch(ConcurrencyConflictException) when (attempt < MaxAttempts && message is not IVersionedCommand)
                {
                    attempt++;
                    unitOfWork.ClearTrackedChanges();
                    logger.LogWarning(
                        "Conflict in {RequestName}, retrying (attempt {Attempt} of {MaxAttempts})",
                        typeof(TMessage).Name,
                        attempt,
                        MaxAttempts);
                    await Task.Delay(Random.Shared.Next(20, 100) * attempt, cancellationToken);
                }
                catch(ConcurrencyConflictException)
                {
                    unitOfWork.ClearTrackedChanges();
                    return TResponse.ValidationFailure(Errors.ConcurrencyConflict);
                }
            }
        }
    }
}
