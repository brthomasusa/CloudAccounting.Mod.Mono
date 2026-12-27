using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.GL.Application.Tenants.GetTenants;

public sealed record GetTenantsQuery() : IQuery<TenantListResponse>;

