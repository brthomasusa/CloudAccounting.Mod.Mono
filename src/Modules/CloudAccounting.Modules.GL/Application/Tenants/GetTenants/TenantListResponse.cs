
namespace CloudAccounting.Modules.GL.Application.Tenants.GetTenants;

public sealed class TenantListResponse
{
    public List<TenantDto> Tenants { get; set; } = [];
}

public sealed record TenantDto
(
    int Id,
    string Name,
    string ContactFirstName,
    string? ContactMiddleName,
    string ContactLastName,
    string ContactTelephone,
    string? ContactFax,
    string? ContactEmail,
    string AddressLine1,
    string? AddressLine2,
    string City,
    string StateCode,
    string Zipcode
);
