using IdentityService.Common.ResultPattern;
using IdentityService.DataAccess.Repositories;
using IdentityService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Features.Logout.Commands;

public sealed record LogoutCommand(string UserId, string? RefreshTokenValue) : IRequest<RequestResponse>
{
    public sealed class Handler(IGenericRepository<RefreshToken> sessions) : IRequestHandler<LogoutCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
            if (command.RefreshTokenValue is { Length: 43 } token)
            {
                var hash = RefreshToken.HashToken(token);
                var removed = await sessions.Get(s => s.UserId == command.UserId && s.TokenHash == hash
                        && s.RotatedAtUtc == null && s.ExpiresAtUtc > DateTimeOffset.UtcNow)
                    .ExecuteDeleteAsync(cancellationToken);
                if (removed == 1)
                    return RequestResponse.Ok("Logged out.");
            }

            return RequestResponse.Fail("Invalid refresh token.", 401, errorCode: "invalid_refresh_token");
        }
    }
}
