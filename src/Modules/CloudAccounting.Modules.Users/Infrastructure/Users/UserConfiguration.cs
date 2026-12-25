using CloudAccounting.Modules.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CloudAccounting.Modules.Users.Infrastructure.Users;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user", schema: "users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName).HasMaxLength(200);

        builder.Property(u => u.LastName).HasMaxLength(200);

        builder.Property(u => u.Email).HasMaxLength(300);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasIndex(u => u.IdentityId).IsUnique();

        builder.HasData(
            CreateUser(
                Guid.Parse("a299f42e-3c9d-4d37-8ea8-a6735b68fe89"),
                "System",
                "Administrator",
                "admin@cloudcomputing.com",
                "b30d384f-0944-4d98-ac1f-47f420500ce1",
                Guid.Parse("e9c28d8f-37f7-4948-b21a-28eb954f3791")
            )
        );
    }

    private static object CreateUser
    (
        Guid Id,
        string firstName,
        string lastName,
        string email,
        string identityId,
        Guid companyId
    )
    {
        return new
        {
            Id,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            IdentityId = identityId,
            CompanyId = companyId
        };
    }
}

