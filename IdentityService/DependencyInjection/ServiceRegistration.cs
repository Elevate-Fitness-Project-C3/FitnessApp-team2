using System.Threading.RateLimiting;
using System.Text;
using FluentValidation;
using IdentityService.Common.ResultPattern;
using IdentityService.DataAccess;
using IdentityService.DataAccess.Context;
using IdentityService.DataAccess.Repositories;
using IdentityService.Domain.Entities;
using IdentityService.Features.Register.Commands;
using IdentityService.Features.Register.Validators;
using IdentityService.Features.Register.ViewModels;
using IdentityService.Services.Email;
using IdentityService.Services.JwtServices;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace IdentityService.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddIdentityService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Database Configuration

        var connectionString =
            configuration.GetConnectionString("IdentityDatabase")
            ?? throw new InvalidOperationException(
                "IdentityDatabase connection string is missing.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));


        // 2. Identity Configuration

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;

            options.SignIn.RequireConfirmedEmail = true;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;

            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddSignInManager();


        // 3. Data Access

        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        services.AddScoped<UnitOfWork>();


        // 4. MediatR

        services.AddMediatR(typeof(ServiceRegistration).Assembly);


        // 5. FluentValidation

        services.AddScoped<
            IValidator<RegisterCommand>,
            RegisterValidator>();

        services.AddTransient<
            IPipelineBehavior<
                RegisterCommand,
                RequestResponse<RegisterViewModel>>,
            RegisterValidationBehavior>();


        // 6. Application Services

        services.AddSingleton(TimeProvider.System);

        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IEmailSender, EmailSender>();


        // 7. Email Configuration

        var emailSettings = configuration
            .GetRequiredSection("EmailSettings")
            .Get<EmailSettings>()
            ?? throw new InvalidOperationException(
                "EmailSettings is missing.");

        services.AddSingleton(emailSettings);


        // 8. JWT Configuration

        var jwtOptions = configuration
            .GetRequiredSection("Jwt")
            .Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "Jwt settings are missing.");

        services.AddSingleton(jwtOptions);

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,

                    ValidateIssuerSigningKey = true,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    RoleClaimType = "roles",
                    NameClaimType = "sub",

                    ValidAlgorithms =
                        [SecurityAlgorithms.HmacSha256]
                };
        });


        // 9. Authorization

        services.AddAuthorization();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("registration", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
        });

        return services;
    }
}