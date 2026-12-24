using CloudAccounting.Common.Application.Clock;

namespace CloudAccounting.Common.Infrastructure.Clock;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
