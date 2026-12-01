using Gym.Contracts;
using IdentityService.Common.ResultPattern;
using IdentityService.DataAccess;
using IdentityService.Features.Register.Commands;
using IdentityService.Features.Register.Notifications;
using IdentityService.Features.Register.Queries;
using IdentityService.Features.Register.ViewModels;
using MassTransit;
using MediatR;

namespace IdentityService.Features.Register.Orchestrators;

public sealed class RegisterOrchestrator
    : IRequestHandler<RegisterCommand, RequestResponse<RegisterViewModel>>
{
    private readonly IMediator _mediator;
    private readonly UnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publisher;

    public RegisterOrchestrator(IMediator mediator, UnitOfWork unitOfWork, IPublishEndpoint publisher)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task<RequestResponse<RegisterViewModel>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {

        var email = command.Email.Trim();
        SendVerificationEmailNotification? verificationEmail = null;
        var existingEmail = await _mediator.Send(new EmailExistsQuery(email), cancellationToken);

        if (!existingEmail.Success)
        {
            return RequestResponse<RegisterViewModel>.Fail(
                existingEmail.Message, existingEmail.StatusCode, existingEmail.Errors, existingEmail.ErrorCode);
        }

        if (existingEmail.Data!.Exists)
        {
            return RequestResponse<RegisterViewModel>.Fail(
                "Email already exists.",
                StatusCodes.Status409Conflict,
                errorCode: "email_already_exists");
        }
        var result = await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _mediator.Send(
                new CreateUserCommand(
                    command.Name, email, command.Password),
                cancellationToken);

            if (!user.Success)
            {
                return RequestResponse<RegisterViewModel>.Fail(
                    user.Message,
                    user.StatusCode,
                    user.Errors,
                    user.ErrorCode);
            }

            var userId = user.Data!.UserId;

            var role = await _mediator.Send(
                new AssignUserRoleCommand(userId),
                cancellationToken);

            if (!role.Success)
            {
                return RequestResponse<RegisterViewModel>.Fail(
                    role.Message,
                    role.StatusCode,
                    role.Errors,
                    role.ErrorCode);
            }

            var otp = await _mediator.Send(
                new CreateEmailVerificationCodeCommand(userId),
                cancellationToken);

            if (!otp.Success)
            {
                return RequestResponse<RegisterViewModel>.Fail(
                    otp.Message,
                    otp.StatusCode,
                    otp.Errors,
                    otp.ErrorCode);
            }

            var code = otp.Data!;

            verificationEmail = new SendVerificationEmailNotification(
                email,
                code.Code,
                code.ExpiresAtUtc,
                userId);

            await _publisher.Publish(
                new UserRegistered(userId),
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<RegisterViewModel>.Ok(
                new RegisterViewModel(userId, email, false, "pending"),
                "Your account was created.",
                StatusCodes.Status201Created);

        }, cancellationToken);

        if (!result.Success)
            return result;

        if (verificationEmail is null)
            throw new InvalidOperationException("Verification notification was not created.");

        try
        {
            await _mediator.Publish(verificationEmail,CancellationToken.None);
        }
        catch (Exception)
        {
            return RequestResponse<RegisterViewModel>.Ok(
                result.Data!,
                "Your account was created, but the verification email could not be sent. Request another code in one minute.",
                StatusCodes.Status201Created);
        }

        return result;
    }
}

