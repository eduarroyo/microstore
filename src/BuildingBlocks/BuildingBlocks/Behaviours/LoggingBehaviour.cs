using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BuildingBlocks.Behaviours;

public partial class LoggingBehaviour<TRequest, TResponse>
    (ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
    where TResponse : notnull
{
    [LoggerMessage
    (
        EventId = 1,
        Level = LogLevel.Information,
        Message = "[START] Handle request={RequestType} - Response={ResponseType} - RequestData={Request}"
    )]
    private static partial void LogStartRequest
    (
        ILogger logger,
        Type requestType,
        Type responseType,
        TRequest request
    );

    [LoggerMessage
    (
        EventId = 2,
        Level = LogLevel.Information,
        Message = "[END] Handled {ResponseType} with {Response}"
    )]
    private static partial void LogEndRequest
    (
        ILogger logger,
        Type responseType,
        TResponse response
    );

    [LoggerMessage
    (
        EventId = 3,
        Level = LogLevel.Warning,
        Message = "[PERFORMANCE] The request {RequestType} took {TimeTaken} seconds"
    )]
    private static partial void LogPerformanceWarning
    (
        ILogger logger,
        Type requestType,
        TimeSpan timeTaken
    );

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        LogStartRequest(logger, typeof(TRequest), typeof(TResponse), request);

        var timer = new Stopwatch();
        timer.Start();

        TResponse response = await next(cancellationToken);

        timer.Stop();
        TimeSpan timeTaken = timer.Elapsed;
        if (timeTaken.Seconds > 3)
        {
            LogPerformanceWarning(logger, typeof(TRequest), timeTaken);
        }

        LogEndRequest(logger, typeof(TResponse), response);
        return response;
    }
}
