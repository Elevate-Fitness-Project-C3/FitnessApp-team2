using IdentityService.Common.ResultPattern;
using IdentityService.Domain.Entities;
using IdentityService.Features.Register.DTOs;
using MediatR;
using Microsoft.AspNetCore.Identity;


namespace IdentityService.Features.Register.Commands;

public record CreateUserCommand(string name, string email, string password) : IRequest<RequestResponse<CreatedUserDto>>
{
    public sealed class Handler(UserManager<ApplicationUser> userManager)
        : IRequestHandler<CreateUserCommand, RequestResponse<CreatedUserDto>>
    {
        public async Task<RequestResponse<CreatedUserDto>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
        {
            var email = command.email.Trim();
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = command.name.Trim(),
                UserName = email,
                Email = email,
                EmailConfirmed = false,
                CreatedAtUtc = DateTime.UtcNow,
                LockoutEnabled = true
            };

           var result = await userManager.CreateAsync(user, command.password);


            if (!result.Succeeded)
            {
                var erroes = new Dictionary<string, string[]>
                {
                    ["register"] = result.Errors.Select(e => e.Description).ToArray()
                };
                return RequestResponse<CreatedUserDto>.Fail("regiater not success", 400, erroes);

            }
            return RequestResponse<CreatedUserDto>.Ok(new CreatedUserDto(user.Id));
        }
    }
}
