using CloudAccounting.Modules.GL.Domain.Tenants;
using CloudAccounting.Modules.GL.Domain.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CloudAccounting.Modules.GL.Infrastructure.Tenants;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants", schema: "gl");
        builder.HasKey(b => b.Id).HasName("GL_TENANT_PKY");
        builder.HasIndex(b => b.Name).IsUnique();

        builder.HasMany<Company>().WithOne().HasForeignKey(c => c.TenantId);

        builder.HasData(
                new
                {
                    Id = Guid.Parse("e9c28d8f-37f7-4948-b21a-28eb954f3791"),
                    Name = "Cloud Accounting, LLC",
                    ContactFirstName = "Brian",
                    ContactMiddleName = "Z",
                    ContactLastName = "Thomas",
                    ContactTelephone = "972-555-5555",
                    ContactFax = "972-555-1234",
                    ContactEmail = "admin@cloudaccounting.com",
                    AddressLine1 = "10740 N. Central Expressway",
                    AddressLine2 = "Suite 300",
                    City = "Dallas",
                    StateCode = "TX",
                    Zipcode = "75231",
                    CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = Guid.Parse("f9442f1b-806a-4a53-bfd9-930113aaf191"),
                    Name = "Henry Q & Associates",
                    ContactFirstName = "Henry",
                    ContactMiddleName = "J",
                    ContactLastName = "Quebec",
                    ContactTelephone = "214-555-5555",
                    ContactFax = "214-555-1234",
                    ContactEmail = "h.quebec@henryqassociates.com",
                    AddressLine1 = "1455 Munger Ave",
                    AddressLine2 = "",
                    City = "Dallas",
                    StateCode = "TX",
                    Zipcode = "75214",
                    CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
                },
                new
                {
                    Id = Guid.Parse("8b389dd6-63cc-439a-926c-d328d42519de"),
                    Name = "RAO Capital Fund, LLC",
                    ContactFirstName = "Shawn",
                    ContactMiddleName = "J",
                    ContactLastName = "Rao",
                    ContactTelephone = "214-555-5555",
                    ContactFax = "214-555-1234",
                    ContactEmail = "shawn.rao@raocapital.com",
                    AddressLine1 = "5204 Reiger Ave",
                    AddressLine2 = "1",
                    City = "Dallas",
                    StateCode = "TX",
                    Zipcode = "75214",
                    CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
                }
            );
    }
}
