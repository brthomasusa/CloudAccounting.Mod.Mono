namespace CloudAccounting.Modules.GL.Application.Tenants.GetTenant;

public sealed record TenantResponse(
    Guid Id,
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

