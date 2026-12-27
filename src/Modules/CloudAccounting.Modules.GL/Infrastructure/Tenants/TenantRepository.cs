using CloudAccounting.Modules.GL.Domain.Tenants;
using CloudAccounting.Modules.GL.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace CloudAccounting.Modules.GL.Infrastructure.Tenants;

public sealed class TenantRepository(GlDbContext context) : ITenantRepository
{
    public async Task<Tenant?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Tenants.SingleOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public void Insert(Tenant tenant)
    {
        context.Tenants.Add(tenant);
    }
}
