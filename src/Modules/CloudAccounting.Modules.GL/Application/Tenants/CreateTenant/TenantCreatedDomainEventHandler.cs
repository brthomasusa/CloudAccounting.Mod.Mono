using CloudAccounting.Common.Application.Exceptions;
using CloudAccounting.Common.Application.Messaging;
using CloudAccounting.Common.Domain;
using CloudAccounting.Modules.GL.Application.Companies.GetCompany;
using CloudAccounting.Modules.GL.Domain.Tenants;
using MediatR;
using CloudAccounting.Common.Application.EventBus;
using CloudAccounting.Modules.GL.IntegrationEvents;

namespace CloudAccounting.Modules.GL.Application.Tenants.CreateTenant;

internal sealed class TenantCreatedDomainEventHandler(ISender sender, IEventBus bus)
    : DomainEventHandler<TenantCreatedDomainEvent>
{
    public override async Task Handle(
        TenantCreatedDomainEvent notification,
        CancellationToken cancellationToken = default)
    {
        // In order to create a TenantAdminUser, we first need to retrieve the company information.
        // All TenantAdminUsers belong to the "Cloud Accounting, LLC" company .
        Result<CompanyResponse> companyIdResult = await sender.Send(
            new GetCompanyByNameQuery("Cloud Accounting, LLC"),
            cancellationToken);

        if (companyIdResult.IsFailure)
        {
            throw new CloudAccountingException(nameof(GetCompanyByNameQuery), companyIdResult.Error);
        }

        await bus.PublishAsync(
            new TenantCreatedIntegrationEvent(
                notification.Id,
                notification.OccurredOnUtc,
                notification.TenantId,
                notification.Email,
                notification.Password,
                notification.FirstName,
                notification.LastName,
                companyIdResult.Value.CompanyId),
            cancellationToken);
    }
}

