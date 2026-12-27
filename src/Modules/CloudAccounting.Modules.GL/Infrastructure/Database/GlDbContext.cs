#pragma warning disable IDE1006 // Naming Styles

using CloudAccounting.Common.Infrastructure.Inbox;
using CloudAccounting.Common.Infrastructure.Outbox;
using CloudAccounting.Modules.GL.Application.Data;
using CloudAccounting.Modules.GL.Domain.Companies;
using CloudAccounting.Modules.GL.Domain.Tenants;
using CloudAccounting.Modules.GL.Infrastructure.Companies;
using CloudAccounting.Modules.GL.Infrastructure.Tenants;
using Microsoft.EntityFrameworkCore;


namespace CloudAccounting.Modules.GL.Infrastructure.Database;

public sealed class GlDbContext(DbContextOptions<GlDbContext> options) : DbContext(options), IUnitOfWork
{

    internal DbSet<Tenant> Tenants { get; set; }
    internal DbSet<Company> Company { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.GL);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());

        modelBuilder.ApplyConfiguration(new TenantConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
    }
}
