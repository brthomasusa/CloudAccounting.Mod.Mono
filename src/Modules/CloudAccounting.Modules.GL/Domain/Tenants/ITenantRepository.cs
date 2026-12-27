namespace CloudAccounting.Modules.GL.Domain.Tenants;

public interface ITenantRepository
{
    Task<Tenant?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(Tenant tenant);
}
