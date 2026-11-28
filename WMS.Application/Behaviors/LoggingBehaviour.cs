using Mediator;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using WMS.Core.Common;

namespace WMS.Application.Behaviors
{
    public sealed class LoggingBehaviour<TMessage, TResponse>(
        ILogger<LoggingBehaviour<TMessage, TResponse>> logger)
        : IPipelineBehavior<TMessage, TResponse>
        where TMessage : IMessage
        where TResponse : Result
    {
        public async ValueTask<TResponse> Handle(
            TMessage message,
            MessageHandlerDelegate<TMessage, TResponse> next,
            CancellationToken cancellationToken)
        {
            string requestName = typeof(TMessage).Name;
            var stopwatch = Stopwatch.StartNew();

            TResponse response = await next(message, cancellationToken);

            stopwatch.Stop();

            if(response.IsSuccess)
            {
                logger.LogInformation(
                    "{RequestName} handled in {ElapsedMs} ms",
                    requestName,
                    stopwatch.ElapsedMilliseconds);
            }
            else if(response.Error!.Type == ErrorType.Validation)
            {
                logger.LogInformation(
                    "{RequestName} rejected by validation: {ErrorDescription}",
                    requestName,
                    response.Error.Description);
            }
            else
            {
                logger.LogWarning(
                    "{RequestName}, failed in {ElapsedMs} ms: {ErrorTitle} ({ErrorType})",
                    requestName,
                    stopwatch.ElapsedMilliseconds,
                    response.Error.Title,
                    response.Error.Type);
            }

            return response;
        }
    }
}
