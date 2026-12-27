using CloudAccounting.Common.Domain;
using CloudAccounting.Common.Presentation.Endpoints;
using CloudAccounting.Common.Presentation.Results;
using CloudAccounting.Modules.GL.Application.Tenants.GetTenant;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CloudAccounting.Modules.GL.Presentation.Tenants;

internal sealed class GetTenant : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenants/{gid}", async (Guid gid, ISender sender) =>
        {
            Result<TenantResponse> result = await sender.Send(new GetTenantQuery(gid));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .WithTags(Tags.Tenants)
        .RequireAuthorization();
    }
}
