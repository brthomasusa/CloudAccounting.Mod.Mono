using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.GL.Application.Tenants.CreateTenant;

public sealed record CreateTenantCommand
(
    string Name,
    string ContactFirstName,
    string? ContactMiddleName,
    string ContactLastName,
    string ContactTelephone,
    string? ContactFax,
    string ContactEmail,
    string ContactPassword,
    string AddressLine1,
    string? AddressLine2,
    string City,
    string StateCode,
    string Zipcode
) : ICommand<Guid>;
