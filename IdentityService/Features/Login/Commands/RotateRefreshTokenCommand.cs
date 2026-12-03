using IdentityService.DataAccess;
using IdentityService.DataAccess.Repositories;
using IdentityService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Features.Login.Commands;

public sealed record RotateRefreshTokenCommand(string OldHash, RefreshToken Replacement) : IRequest<bool>
{
    public sealed class Handler(IGenericRepository<RefreshToken> sessions, UnitOfWork unitOfWork)
        : IRequestHandler<RotateRefreshTokenCommand, bool>
    {
        public async Task<bool> Handle(RotateRefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var rotated = false;
            await unitOfWork.ExecuteAsync(async () =>
            {
                var now = DateTimeOffset.UtcNow;
                var updated = await sessions.Get(s => s.TokenHash == command.OldHash && s.RotatedAtUtc == null
                        && s.ExpiresAtUtc > now && s.User.EmailConfirmed && s.User.IsEnabled)
                    .ExecuteUpdateAsync(update => update.SetProperty(s => s.RotatedAtUtc, now), cancellationToken);
                if (updated == 0)
                    return;

                await sessions.AddAsync(command.Replacement, cancellationToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                rotated = true;
            }, cancellationToken);
            return rotated;
        }
    }
}
