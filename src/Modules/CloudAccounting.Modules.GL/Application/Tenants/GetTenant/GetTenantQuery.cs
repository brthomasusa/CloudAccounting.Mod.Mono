using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.GL.Application.Tenants.GetTenant;

public sealed record GetTenantQuery(Guid TenantId) : IQuery<TenantResponse>;
