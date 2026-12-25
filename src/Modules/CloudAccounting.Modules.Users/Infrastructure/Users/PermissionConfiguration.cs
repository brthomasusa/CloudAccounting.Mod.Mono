using CloudAccounting.Modules.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CloudAccounting.Modules.Users.Infrastructure.Users;

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(p => p.Code);

        builder.Property(p => p.Code).HasMaxLength(100);

        builder.HasData(
            Permission.GetUser,
            Permission.RegisterUser,
            Permission.ModifyUser,
            Permission.DeactivateUser,
            Permission.CreateTenant,
            Permission.ModifyTenant,
            Permission.DeleteTenant,
            Permission.GetTenant,
            Permission.GetCompany,
            Permission.CreateCompany,
            Permission.ModifyCompany,
            Permission.DeleteCompany);

        builder
            .HasMany<Role>()
            .WithMany()
            .UsingEntity(joinBuilder =>
            {
                joinBuilder.ToTable("role_permissions");

                joinBuilder.HasData(
                    //  SystemAdmin permissions
                    CreateRolePermission(Role.SystemAdmin, Permission.GetUser),
                    CreateRolePermission(Role.SystemAdmin, Permission.RegisterUser),
                    CreateRolePermission(Role.SystemAdmin, Permission.ModifyUser),
                    CreateRolePermission(Role.SystemAdmin, Permission.DeactivateUser),
                    CreateRolePermission(Role.SystemAdmin, Permission.GetTenant),
                    CreateRolePermission(Role.SystemAdmin, Permission.CreateTenant),
                    CreateRolePermission(Role.SystemAdmin, Permission.ModifyTenant),
                    CreateRolePermission(Role.SystemAdmin, Permission.DeleteTenant),
                    // TenantAdmin permissions
                    CreateRolePermission(Role.TenantAdmin, Permission.GetUser),
                    CreateRolePermission(Role.TenantAdmin, Permission.RegisterUser),
                    CreateRolePermission(Role.TenantAdmin, Permission.ModifyUser),
                    CreateRolePermission(Role.TenantAdmin, Permission.DeactivateUser),
                    CreateRolePermission(Role.TenantAdmin, Permission.GetCompany),
                    CreateRolePermission(Role.TenantAdmin, Permission.CreateCompany),
                    CreateRolePermission(Role.TenantAdmin, Permission.ModifyCompany),
                    CreateRolePermission(Role.TenantAdmin, Permission.DeleteCompany),
                    // CompanyAdmin permissions
                    CreateRolePermission(Role.CompanyAdmin, Permission.GetUser),
                    CreateRolePermission(Role.CompanyAdmin, Permission.RegisterUser),
                    CreateRolePermission(Role.CompanyAdmin, Permission.ModifyUser),
                    CreateRolePermission(Role.CompanyAdmin, Permission.DeactivateUser)
                );
            });
    }

    private static object CreateRolePermission(Role role, Permission permission)
    {
        return new
        {
            RoleName = role.Name,
            PermissionCode = permission.Code
        };
    }
}
