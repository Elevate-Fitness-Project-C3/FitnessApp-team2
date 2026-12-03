using IdentityService.Common.ResultPattern;
using IdentityService.DataAccess.Repositories;
using IdentityService.Domain.Entities;
using IdentityService.Features.Login.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Features.Login.Commands;

public sealed record RejectRefreshTokenCommand(string TokenHash) : IRequest<RequestResponse<LoginSessionDto>>
{
    public sealed class Handler(IGenericRepository<RefreshToken> sessions, ILogger<Handler> logger)
        : IRequestHandler<RejectRefreshTokenCommand, RequestResponse<LoginSessionDto>>
    {
        public async Task<RequestResponse<LoginSessionDto>> Handle(RejectRefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var reused = await sessions.Get(s => s.TokenHash == command.TokenHash && s.RotatedAtUtc != null)
                .Select(s => new { s.Id, s.UserId })
                .SingleOrDefaultAsync(cancellationToken);

            if (reused != null)
                logger.LogWarning(new EventId(4004, "RefreshTokenReuse"),
                    "Rotated refresh token reused for record {RecordId} and user {UserId}.", reused.Id, reused.UserId);

            return RequestResponse<LoginSessionDto>.Fail("Invalid refresh token.", 401, errorCode: "invalid_refresh_token");
        }
    }
}
