using System.Net.Mail;
using IdentityService.Common.ResultPattern;
using IdentityService.DataAccess;
using IdentityService.DataAccess.Repositories;
using IdentityService.Domain.Entities;
using IdentityService.Features.Register.Commands;
using IdentityService.Features.Register.Notifications;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Features.VerifyEmail.Commands;

public sealed record ResendVerificationEmailCommand(string? Email) : IRequest<RequestResponse>
{
    public sealed class Handler(
        IGenericRepository<EmailVerificationCode> codes, ILookupNormalizer normalizer,
        IMediator mediator, UnitOfWork unitOfWork, ILogger<Handler> logger)
        : IRequestHandler<ResendVerificationEmailCommand, RequestResponse>
    {
        public async Task<RequestResponse> Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
        {
            var email = request.Email?.Trim();

            if (email is not { Length: > 0 and <= 256 } || !MailAddress.TryCreate(email, out var address) || address.Address != email)
                return RequestResponse.Fail("Enter a valid email address.");

            var accepted = RequestResponse.Ok("If verification is pending, check your email. Allow one minute between requests.", 202);
            var normalized = normalizer.NormalizeEmail(email);

            var cutoff = DateTime.UtcNow.AddMinutes(-1);

            var eligible = codes.Get(code => code.User.NormalizedEmail == normalized && !code.User.EmailConfirmed
                && code.User.IsEnabled && code.CreatedAtUtc <= cutoff);

            var recipient = await eligible.Select(code => new { code.UserId, code.User.Email })
                .SingleOrDefaultAsync(cancellationToken);

            if (recipient is null)
                return accepted;

            var result = await unitOfWork.ExecuteAsync<SendVerificationEmailNotification?>(async () =>
            {
                // Recheck eligibility under the write lock before replacing the previous code.
                var removed = await eligible.Where(code => code.UserId == recipient.UserId).ExecuteDeleteAsync(cancellationToken);
                if (removed == 0)
                    return RequestResponse<SendVerificationEmailNotification?>.Ok(null);

                var created = await mediator.Send(new CreateEmailVerificationCodeCommand(recipient.UserId), cancellationToken);
                if (!created.Success)
                    return RequestResponse<SendVerificationEmailNotification?>.Fail(created.Message, created.StatusCode);

                await unitOfWork.SaveChangesAsync(cancellationToken);
                var otp = created.Data!;
                return RequestResponse<SendVerificationEmailNotification?>.Ok(
                    new(recipient.Email!, otp.Code, otp.ExpiresAtUtc, recipient.UserId));
            }, cancellationToken);

            if (!result.Success)
                return RequestResponse.Fail(result.Message, result.StatusCode);
            if (result.Data is { } notification)
            {
                try
                {
                    await mediator.Publish(notification, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    logger.LogWarning("Verification email delivery failed ({ErrorType}).", ex.GetType().Name);
                }
            }

            return accepted;
        }
    }
}
