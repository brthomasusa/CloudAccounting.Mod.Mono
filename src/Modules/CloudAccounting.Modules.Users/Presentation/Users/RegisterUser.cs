using CloudAccounting.Common.Domain;
using CloudAccounting.Common.Presentation.Endpoints;
using CloudAccounting.Common.Presentation.Results;
using CloudAccounting.Modules.Users.Application.Users.RegisterUser;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CloudAccounting.Modules.Users.Presentation.Users;

internal sealed class RegisterUser : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/register", async (Request request, ISender sender) =>
            {
                Result<Guid> result = await sender.Send(new RegisterUserCommand(
                    request.Email!,
                    request.Password!,
                    request.FirstName!,
                    request.LastName!,
                    request.CompanyId));

                return result.Match(Results.Ok, ApiResults.Problem);
            })
            .AllowAnonymous()
            .WithTags(Tags.Users);
    }

    internal sealed class Request
    {
        public string? Email { get; init; }

        public string? Password { get; init; }

        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        public Guid CompanyId { get; init; }
    }
}
