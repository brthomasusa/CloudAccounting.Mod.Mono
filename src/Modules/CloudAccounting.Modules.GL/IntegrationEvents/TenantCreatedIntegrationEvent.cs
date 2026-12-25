using CloudAccounting.Common.Application.EventBus;

namespace CloudAccounting.Modules.GL.IntegrationEvents;

public sealed class TenantCreatedIntegrationEvent : IntegrationEvent
{
    public TenantCreatedIntegrationEvent
    (
        Guid id,
        DateTime occuredOnUtc,
        Guid tenantId,
        string email,
        string password,
        string firstName,
        string lastName,
        Guid companyId
    ) : base(id, occuredOnUtc)
    {
        TenantId = tenantId;
        Email = email;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        CompanyId = companyId;
    }

    public Guid TenantId { get; init; }
    public string Email { get; init; }
    public string Password { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public Guid CompanyId { get; init; }

}
