using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Domain.Companies;

public class Company : Entity
{
    private Company() { }

    public Guid Id { get; private set; }

    public Guid TenantId { get; set; }

    public string? CompanyName { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? StateCode { get; set; }

    public string? Zipcode { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    public string? DomainName { get; set; }

    public string? FullAddress()
        => $"{AddressLine1} {(AddressLine2 != null ? AddressLine2 : "")} {City}, {StateCode} {Zipcode} ";

    public DateTime CreatedOn { get; init; }
    public DateTime ModifiedOn { get; set; }

    public static Company Create
    (
        Guid tenantId,
        string companyName,
        string line1,
        string? line2,
        string city,
        string stateCode,
        string zipCode,
        string telephone,
        string? fax,
        string domainName
    )
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CompanyName = companyName,
            AddressLine1 = line1,
            AddressLine2 = line2,
            City = city,
            StateCode = stateCode,
            Zipcode = zipCode,
            Phone = telephone,
            Fax = fax,
            DomainName = domainName,
            CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
            ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
        };
        return company;
    }
}
