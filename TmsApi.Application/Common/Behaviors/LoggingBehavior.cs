using MediatR;
using Microsoft.Extensions.Logging;

namespace TmsApi.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        logger.LogInformation("Handling MediatR request {RequestName}: {@Request}", requestName, request);

        var response = await next();

        logger.LogInformation("Handled MediatR request {RequestName} successfully.", requestName);

        return response;
    }
}