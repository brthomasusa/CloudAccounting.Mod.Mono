namespace CloudAccounting.Modules.Users.Domain.Users;

public sealed class Permission
{
    // User permissions needed by SystemAdmin,TenantAdmin and CompanyAdmin roles
    public static readonly Permission GetUser = new("users:read");
    public static readonly Permission RegisterUser = new("users:register");
    public static readonly Permission ModifyUser = new("users:update");
    public static readonly Permission DeactivateUser = new("users:deactivate");

    // Tenant permissions needed by SystemAdmin role
    public static readonly Permission GetTenant = new("tenants:read");
    public static readonly Permission CreateTenant = new("tenants:create");
    public static readonly Permission ModifyTenant = new("tenants:update");
    public static readonly Permission DeleteTenant = new("tenants:delete");

    // Company permissions needed by TenantAdmin role
    public static readonly Permission GetCompany = new("companies:read");
    public static readonly Permission CreateCompany = new("companies:create");
    public static readonly Permission ModifyCompany = new("companies:update");
    public static readonly Permission DeleteCompany = new("companies:delete");

    public Permission(string code)
    {
        Code = code;
    }

    public string Code { get; }
}
