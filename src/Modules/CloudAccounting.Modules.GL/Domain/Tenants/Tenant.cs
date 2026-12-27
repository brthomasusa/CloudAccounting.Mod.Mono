using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Domain.Tenants;

public sealed class Tenant : Entity
{
    private Tenant() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string ContactFirstName { get; private set; }
    public string? ContactMiddleName { get; private set; }
    public string ContactLastName { get; private set; }

    public string ContactTelephone { get; private set; }
    public string? ContactFax { get; private set; }
    public string? ContactEmail { get; private set; }
    public string ContactPassword { get; }
    public string AddressLine1 { get; private set; }
    public string? AddressLine2 { get; private set; }
    public string City { get; private set; }
    public string StateCode { get; private set; }
    public string Zipcode { get; private set; }

    public string? FullName() =>
        $"{ContactFirstName} {(ContactMiddleName != null ? ContactMiddleName : "")} {ContactLastName}";

    public string? FullAddress()
        => $"{AddressLine1} {(AddressLine2 != null ? AddressLine2 : "")} {City}, {StateCode} {Zipcode} ";

    public DateTime CreatedOn { get; init; }
    public DateTime ModifiedOn { get; private set; }

    public static Tenant Create
    (
        string name,
        string firstName,
        string? middleName,
        string lastName,
        string telephone,
        string? fax,
        string email,
        string password,
        string line1,
        string? line2,
        string city,
        string stateCode,
        string zipCode
    )
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name,
            ContactFirstName = firstName,
            ContactMiddleName = middleName!,
            ContactLastName = lastName,
            ContactTelephone = telephone,
            ContactFax = fax!,
            ContactEmail = email,
            AddressLine1 = line1,
            AddressLine2 = line2!,
            City = city,
            StateCode = stateCode,
            Zipcode = zipCode,
            CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
            ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
        };

        tenant.Raise(new TenantCreatedDomainEvent(tenant.Id, email, password, firstName, lastName));

        return tenant;
    }
}
