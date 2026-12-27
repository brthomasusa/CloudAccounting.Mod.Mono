using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Domain.Tenants;

public static class TenantErrors
{
    public static Error NotFound(Guid tenantId) =>
        Error.NotFound("Tenant.NotFound", $"The tenant with the identifier {tenantId} was not found");

    public static readonly Error DuplicateTenantName = Error.Problem(
        "Tenant.DuplicateTenantName",
        "A tenant with the same name already exists");
}
