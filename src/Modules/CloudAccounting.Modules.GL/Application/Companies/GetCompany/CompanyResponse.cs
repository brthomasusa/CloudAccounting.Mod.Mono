namespace CloudAccounting.Modules.GL.Application.Companies.GetCompany;

public sealed record CompanyResponse
(
    Guid CompanyId,
    Guid TenantId,
    string CompanyName,
    string AddressLine1,
    string AddressLine2,
    string City,
    string StateCode,
    string Zipcode,
    string Phone,
    string Fax,
    string DomainName
);

