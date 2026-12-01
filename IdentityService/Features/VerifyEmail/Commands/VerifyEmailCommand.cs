using IdentityService.Common.ResultPattern;
using IdentityService.DataAccess;
using IdentityService.DataAccess.Repositories;
using IdentityService.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Features.VerifyEmail.Commands;

public sealed record VerifyEmailCommand(string? UserId, string? Code) : IRequest<RequestResponse>
{
    public sealed class Handler(IGenericRepository<EmailVerificationCode> codes, UnitOfWork unitOfWork)
        : IRequestHandler<VerifyEmailCommand, RequestResponse>
    {
        private const int MaximumAttempts = 5;
        private static readonly PasswordHasher<EmailVerificationCode> Hasher = new();

        public async Task<RequestResponse> Handle(VerifyEmailCommand command, CancellationToken cancellationToken)
        {
            var invalid = RequestResponse.Fail("Invalid or expired verification code.", errorCode: "invalid_verification_code");
            if (string.IsNullOrEmpty(command.UserId) || command.Code is not { Length: 6 } || !command.Code.All(char.IsAsciiDigit))
                return invalid;

            var result = await unitOfWork.ExecuteAsync(async () =>
            {
                var userCode = codes.Get(code => code.UserId == command.UserId, tracking: true);
                var updated = await userCode
                    .Where(code => code.ExpiresAtUtc > DateTime.UtcNow && code.AttemptCount < MaximumAttempts)
                    .ExecuteUpdateAsync(update => update.SetProperty(code => code.AttemptCount, code => code.AttemptCount + 1),
                        cancellationToken);
                if (updated == 0)
                    return RequestResponse<bool>.Ok(false);

                var code = await userCode.Include(code => code.User).SingleAsync(cancellationToken);
                if (Hasher.VerifyHashedPassword(code, code.CodeHash, command.Code) == PasswordVerificationResult.Failed)
                    return RequestResponse<bool>.Ok(false); // Commit the failed attempt.

                code.User.EmailConfirmed = true;
                codes.Delete(code);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return RequestResponse<bool>.Ok(true);
            }, cancellationToken);

            return result.Data ? RequestResponse.Ok("Email verified.") : invalid;
        }
    }
}
