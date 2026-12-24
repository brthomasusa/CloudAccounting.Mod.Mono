using Microsoft.AspNetCore.Routing;

namespace CloudAccounting.Common.Presentation.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
