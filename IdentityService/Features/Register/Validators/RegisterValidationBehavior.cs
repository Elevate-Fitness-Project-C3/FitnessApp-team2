using FluentValidation;
using IdentityService.Common.ResultPattern;
using IdentityService.Features.Register.Commands;
using IdentityService.Features.Register.ViewModels;
using MediatR;

namespace IdentityService.Features.Register.Validators;

public sealed class RegisterValidationBehavior(IValidator<RegisterCommand> validator)
    : IPipelineBehavior<RegisterCommand, RequestResponse<RegisterViewModel>>
{
    public async Task<RequestResponse<RegisterViewModel>> Handle(RegisterCommand request,
        CancellationToken cancellationToken, RequestHandlerDelegate<RequestResponse<RegisterViewModel>> next)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (validation.IsValid)
            return await next();

        return RequestResponse<RegisterViewModel>.Fail("Invalid registration details.",
            StatusCodes.Status400BadRequest, validation.ToDictionary(), "validation_failed");
    }
}
