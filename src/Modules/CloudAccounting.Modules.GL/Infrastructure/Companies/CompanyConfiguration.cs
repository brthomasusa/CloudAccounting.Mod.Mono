using CloudAccounting.Modules.GL.Domain.Companies;
using CloudAccounting.Modules.GL.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CloudAccounting.Modules.GL.Infrastructure.Companies;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("company", schema: "gl");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.CompanyName).IsRequired().HasMaxLength(200);
        builder.HasIndex(c => c.CompanyName).IsUnique();
        builder.Property(c => c.TenantId).IsRequired();
        builder.HasIndex(c => c.TenantId);

        builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId);

        // Seed Data configuration
        builder.HasData(
            new
            {
                Id = Guid.Parse("e9c28d8f-37f7-4948-b21a-28eb954f3791"), // HasData REQUIRES explicit primary keys
                TenantId = Guid.Parse("e9c28d8f-37f7-4948-b21a-28eb954f3791"),
                CompanyName = "Cloud Accounting, LLC",
                AddressLine1 = "10740 N. Central Expressway",
                AddressLine2 = "Suite 300",
                City = "Dallas",
                StateCode = "TX",
                Zipcode = "75231",
                Phone = "972-555-5555",
                Fax = "972-555-1234",
                DomainName = "cloudaccounting.com",
                CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = Guid.Parse("a8554d16-4bd5-4123-8a7f-2faae06a5e22"), // HasData REQUIRES explicit primary keys
                TenantId = Guid.Parse("f9442f1b-806a-4a53-bfd9-930113aaf191"),
                CompanyName = "Adventure works Cycles",
                AddressLine1 = "123 Ross Avenue",
                AddressLine2 = "Suite 1000",
                City = "Dallas",
                StateCode = "TX",
                Zipcode = "75214",
                Phone = "972-555-5555",
                Fax = "972-555-1234",
                DomainName = "adventureworkscycles.com",
                CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = Guid.Parse("d6ae6f4a-4382-4843-8ed9-9ef053b86c4e"),
                TenantId = Guid.Parse("f9442f1b-806a-4a53-bfd9-930113aaf191"),
                CompanyName = "Wide World Importers",
                AddressLine1 = "123 Capitol Street",
                AddressLine2 = "Suite 13",
                City = "Dallas",
                StateCode = "TX",
                Zipcode = "75214",
                Phone = "972-555-5555",
                Fax = "972-555-1234",
                DomainName = "WideWorldImporters.com",
                CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = Guid.Parse("edef5e9a-f26e-428e-b20f-66c1b1775322"),
                TenantId = Guid.Parse("8b389dd6-63cc-439a-926c-d328d42519de"),
                CompanyName = "Big Dog Delivery",
                AddressLine1 = "789 Logistics Way",
                AddressLine2 = "Building B",
                City = "Dallas",
                StateCode = "TX",
                Zipcode = "75201",
                Phone = "972-555-9999",
                Fax = "972-555-8888",
                DomainName = "bigdogdelivery.com",
                CreatedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc),
                ModifiedOn = new DateTime(2026, 9, 27, 19, 45, 0, DateTimeKind.Utc)
            }
        );

    }
}
