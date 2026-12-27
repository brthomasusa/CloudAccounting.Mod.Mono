using CloudAccounting.Common.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace CloudAccounting.Common.Application.Messaging;

public sealed class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    public async Task DispatchAsync(
        IEnumerable<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default)
    {
        foreach (IDomainEvent domainEvent in domainEvents)
        {
            // 1. Get the concrete runtime type (e.g., typeof(InvoiceCreatedDomainEvent))
            Type domainEventType = domainEvent.GetType();

            // 2. Construct the closed generic type: IDomainEventHandler<InvoiceCreatedDomainEvent>
            Type handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEventType);

            // 3. Resolve all matching handlers from DI and cast to the non-generic base interface
            IEnumerable<IDomainEventHandler> handlers = serviceProvider
                .GetServices(handlerType)
                .Cast<IDomainEventHandler>();

            // 4. Invoke cleanly without MethodInfo.Invoke()
            foreach (IDomainEventHandler handler in handlers)
            {
                await handler.Handle(domainEvent, cancellationToken);
            }
        }
    }
}
