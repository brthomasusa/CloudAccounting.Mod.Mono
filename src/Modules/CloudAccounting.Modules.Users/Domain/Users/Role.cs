namespace CloudAccounting.Modules.Users.Domain.Users;

public sealed class Role
{
    public static readonly Role SystemAdmin = new("SystemAdmin");
    public static readonly Role TenantAdmin = new("TenantAdmin");
    public static readonly Role CompanyAdmin = new("CompanyAdmin");
    public static readonly Role Accountant = new("Accountant");
    public static readonly Role AccountingClerk = new("AccountingClerk");

    private Role(string name)
    {
        Name = name;
    }

    private Role()
    {
    }

    public string Name { get; private set; }
}
