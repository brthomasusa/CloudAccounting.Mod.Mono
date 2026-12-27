using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Domain.Companies;

public class CompanyErrors
{
    public static Error NotFound(int tenantId) =>
        Error.NotFound("Tenant.NotFound", $"The tenant with the identifier {tenantId} was not found");

    public static readonly Error DuplicateCompanyName = Error.Problem(
        "Company.DuplicateCompanyName",
        "A company with the same name already exists");

    public static Error InvalidTenantIdentifier(int tenantId) =>
        Error.Problem(
            "Company.InvalidTenantIdentifier",
            $"The tenant with the identifier {tenantId} was not found");
}
