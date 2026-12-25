using System.Security.Claims;
using CloudAccounting.Common.Domain;
using CloudAccounting.Common.Infrastructure.Authentication;
using CloudAccounting.Common.Presentation.Endpoints;
using CloudAccounting.Common.Presentation.Results;
using CloudAccounting.Modules.Users.Application.Users.UpdateUser;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CloudAccounting.Modules.Users.Presentation.Users;

internal sealed class UpdateUserProfile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/profile", async (Request request, ClaimsPrincipal claims, ISender sender) =>
            {
                Result result = await sender.Send(new UpdateUserCommand(
                    claims.GetUserId(),
                    request.FirstName!,
                    request.LastName!));

                return result.Match(Results.NoContent, ApiResults.Problem);
            })
            .RequireAuthorization(Permissions.ModifyUser)
            .WithTags(Tags.Users);
    }

    internal sealed class Request
    {
        public string? FirstName { get; init; }

        public string? LastName { get; init; }
    }
}
