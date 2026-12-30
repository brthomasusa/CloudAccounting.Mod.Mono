using Microsoft.Extensions.Logging;
using Wolverine;

namespace CloudAccounting.Common.Application.Behaviors;

public static class ExceptionHandlingMiddleware
{
    public static void OnException(Exception ex, Envelope envelope, ILogger logger)
    {
        logger.LogError(ex,
            "Unhandled exception while executing {MessageType} (MessageId: {MessageId})",
            envelope.MessageType,
            envelope.Id);
    }
}
