using CloudAccounting.Common.Domain;
using CloudAccounting.Common.Presentation.Endpoints;
using CloudAccounting.Common.Presentation.Results;
using CloudAccounting.Modules.GL.Application.Tenants.GetTenants;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CloudAccounting.Modules.GL.Presentation.Tenants;

internal sealed class GetTenants : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenants", async (ISender sender) =>
        {
            Result<TenantListResponse> result = await sender.Send(new GetTenantsQuery());

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithTags(Tags.Tenants)
        .RequireAuthorization();
    }
}
