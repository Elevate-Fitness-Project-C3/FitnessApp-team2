using System.Security.Claims;
using IdentityService.Common.ResultPattern;
using IdentityService.Features.Logout.Commands;
using MediatR;

namespace IdentityService.Features.Logout.Endpoints;

public static class LogoutEndpoint
{
    public sealed record LogoutRequest(string? RefreshToken);

    public static IEndpointRouteBuilder MapLogoutEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/identity/logout", async (
            LogoutRequest request, ClaimsPrincipal user, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var userId = user.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
                return Results.Unauthorized();

            var result = await mediator.Send(new LogoutCommand(userId, request.RefreshToken), cancellationToken);
            return Results.Json(result, statusCode: result.StatusCode);
        })
        .WithName("Logout")
        .WithTags("Identity")
        .RequireAuthorization()
        .Produces<RequestResponse>()
        .Produces(StatusCodes.Status401Unauthorized);

        return endpoints;
    }
}
