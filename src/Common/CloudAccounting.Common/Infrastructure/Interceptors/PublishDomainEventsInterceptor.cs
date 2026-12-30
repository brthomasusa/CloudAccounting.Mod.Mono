using CloudAccounting.Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Wolverine;

namespace CloudAccounting.Common.Infrastructure.Interceptors;

public sealed class PublishDomainEventsInterceptor(IMessageBus messageBus) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            await PublishDomainEventsAsync(eventData.Context, cancellationToken);
        }

        return result;
    }

    private async Task PublishDomainEventsAsync(DbContext context, CancellationToken cancellationToken)
    {
        var domainEvents = context.ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                IReadOnlyCollection<IDomainEvent> events = [.. entity.DomainEvents];
                entity.ClearDomainEvents();
                return events;
            })
            .ToList();

        foreach (IDomainEvent domainEvent in domainEvents)
        {
            // Use InvokeAsync for immediate, synchronous in-process execution
            // (or PublishAsync for async background in-memory queue execution)
            await messageBus.InvokeAsync(domainEvent, cancellationToken);
        }
    }
}
