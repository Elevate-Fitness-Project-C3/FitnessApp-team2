using System.Net.Mail;
using FluentValidation;
using IdentityService.Features.Register.Commands;

namespace IdentityService.Features.Register.Validators;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(command => (command.Name ?? string.Empty).Trim())
            .NotEmpty().MaximumLength(200)
            .OverridePropertyName("name");

        RuleFor(command => (command.Email ?? string.Empty).Trim())
            .Cascade(CascadeMode.Stop)
            .NotEmpty().MaximumLength(256)
            .Must(email => MailAddress.TryCreate(email, out var address) && address.Address == email)
            .WithMessage("Enter a valid email address.")
            .OverridePropertyName("email");

        RuleFor(command => command.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().Length(10, 128)
            .OverridePropertyName("password");
    }
}
