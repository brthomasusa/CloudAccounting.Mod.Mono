using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace CloudAccounting.Common.Application.Behaviors;

public static class RequestLoggingMiddleware
{
    public static Stopwatch Before(Envelope envelope, ILogger logger)
    {
        logger.LogInformation("Processing request {RequestName} ({MessageId})",
            envelope.MessageType,
            envelope.Id);

        return Stopwatch.StartNew();
    }

    public static void Finally(Stopwatch stopwatch, Envelope envelope, ILogger logger, Exception? ex)
    {
        stopwatch.Stop();

        if (ex is null)
        {
            logger.LogInformation("Completed request {RequestName} in {ElapsedMs}ms",
                envelope.MessageType,
                stopwatch.ElapsedMilliseconds);
        }
        else
        {
            logger.LogError(ex, "Request {RequestName} failed after {ElapsedMs}ms",
                envelope.MessageType,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
