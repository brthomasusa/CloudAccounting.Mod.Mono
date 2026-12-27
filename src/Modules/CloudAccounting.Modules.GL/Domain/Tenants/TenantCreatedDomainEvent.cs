using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Domain.Tenants;

public sealed class TenantCreatedDomainEvent(Guid tenantId, string email, string password, string firstName, string lastName) : DomainEvent
{
    public Guid TenantId { get; init; } = tenantId;
    public string Email { get; init; } = email;
    public string Password { get; init; } = password;
    public string FirstName { get; init; } = firstName;
    public string LastName { get; init; } = lastName;
}
