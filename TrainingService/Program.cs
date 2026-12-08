using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TrainingService.Features.Exercises;
using TrainingService.Features.GetProgramWorkouts.Get;
using TrainingService.Features.ProgramWorkout.Create;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Create;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Orchestrators;
using TrainingService.Features.TrainingPrograms.Recommendations.Orchestrators;
using TrainingService.Features.TrainingPrograms.Recommendations.Services;
using TrainingService.Features.TrainingPrograms.Selection.Orchestrators;
using TrainingService.Features.TrainingPrograms.Selection.Services;
using TrainingService.Features.Workouts.Create;
using TrainingService.Features.Workouts.Delete;
using TrainingService.Features.Workouts.Update;
using TrainingService.Features.WorkoutSessions;
using TrainingService.Features.WorkoutSessions.Cancel;
using TrainingService.Features.WorkoutSessions.Complete;
using TrainingService.Features.WorkoutSessions.RecordExercise;
using TrainingService.Features.WorkoutSessions.Start;
using TrainingService.Infrastructure.Repositories.Classes;
using TrainingService.Repositories.Interfaces;
using TrainingService.TrainingProgram.EndPoints;
using TrainingService.Workout.EndPoints;

var builder = WebApplication.CreateBuilder(args);

// Register controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register database context
builder.Services.AddDbContext<
    TrainingService.Infrastructure.Persistence.TrainingProgramDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

// Register Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register orchestrators
builder.Services.AddScoped<CreateProgramWorkoutOrchestrator>();

builder.Services.AddScoped<ValidateProgramOrchestrator>();
builder.Services.AddScoped<PublishProgramOrchestrator>();
builder.Services.AddScoped<ArchiveProgramOrchestrator>();

builder.Services.AddScoped<CreateWorkoutOrchestrator>();
builder.Services.AddScoped<UpdateWorkoutOrchestrator>();
builder.Services.AddScoped<DeleteWorkoutOrchestrator>();
builder.Services.AddScoped<GetActiveProgramWorkoutsOrchestrator>();
builder.Services.AddScoped<GetProgramRecommendationsOrchestrator>();
builder.Services.AddScoped<IPremiumEntitlementService, CoreOnlyPremiumEntitlementService>();
builder.Services.AddScoped<IActiveWorkoutSessionChecker, DbActiveWorkoutSessionChecker>();
builder.Services.AddScoped<SelectProgramOrchestrator>();

// Register workout session orchestrators
builder.Services.AddScoped<StartWorkoutSessionOrchestrator>();
builder.Services.AddScoped<RecordSessionExerciseOrchestrator>();
builder.Services.AddScoped<CompleteWorkoutSessionOrchestrator>();
builder.Services.AddScoped<CancelWorkoutSessionOrchestrator>();

// Register HTTP context accessor & Sync HTTP client for FitnessProfileService (TR-U02)
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<IFitnessProfileClient, FitnessProfileHttpClient>(client =>
{
    var baseUrl = builder.Configuration["Services:FitnessProfile:BaseUrl"] ?? "http://localhost:5007";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(5);
});


// Configure JSON enum serialization
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

// Register RFC 7807 Problem Details
builder.Services.AddProblemDetails();

// Register MediatR
builder.Services.AddMediatR(typeof(Program).Assembly);

// Register FluentValidation validators
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Register MassTransit with EF Core Transactional Outbox (TR-U07)
var rabbitSection = builder.Configuration.GetSection("RabbitMq");
var rabbitPassword = ResolveSecret(
    builder.Configuration,
    "RabbitMq:Password",
    "RABBITMQ_PASSWORD",
    builder.Environment.ContentRootPath)
    ?? throw new InvalidOperationException("RabbitMq:Password configuration or RABBITMQ_PASSWORD environment variable is missing.");

builder.Services.AddMassTransit(bus =>
{
    bus.AddEntityFrameworkOutbox<TrainingService.Infrastructure.Persistence.TrainingProgramDbContext>(outbox =>
    {
        outbox.UseSqlServer();
        outbox.UseBusOutbox();
    });

    bus.UsingRabbitMq((context, rabbit) =>
    {
        rabbit.Host(rabbitSection["Host"] ?? "localhost", "/", host =>
        {
            host.Username(rabbitSection["Username"] ?? "gym");
            host.Password(rabbitPassword);
        });

        rabbit.ConfigureEndpoints(context);
    });
});

// Configure JWT Authentication & Authorization
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = ResolveSecret(
    builder.Configuration,
    "Jwt:SecretKey",
    "JWT_SECRET_KEY",
    builder.Environment.ContentRootPath)
    ?? throw new InvalidOperationException("Jwt:SecretKey configuration or JWT_SECRET_KEY environment variable is missing.");

static string? ResolveSecret(
    IConfiguration configuration,
    string configKey,
    string envKey,
    string contentRootPath)
{
    var configured = !string.IsNullOrWhiteSpace(configuration[envKey])
        ? configuration[envKey]
        : (!string.IsNullOrWhiteSpace(configuration[configKey]) ? configuration[configKey] : null);

    if (!string.IsNullOrWhiteSpace(configured))
    {
        return configured;
    }

    // Read from root .env file if running in local development
    var rootDir = Directory.GetParent(contentRootPath)?.FullName ?? contentRootPath;
    var envFile = Path.Combine(rootDir, ".env");
    if (!File.Exists(envFile))
    {
        return null;
    }

    var prefix = $"{envKey}=";
    foreach (var line in File.ReadAllLines(envFile))
    {
        var trimmed = line.Trim();
        if (trimmed.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return trimmed[prefix.Length..].Trim().Trim('"', '\'');
        }
    }

    return null;
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"] ?? "fittnesservices",

            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"] ?? "angular",

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),

            RoleClaimType = "roles",
            NameClaimType = "sub"
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireAssertion(context =>
        context.User.IsInRole("Admin") ||
        context.User.HasClaim(c => (c.Type == "roles" || c.Type == "role" || c.Type == System.Security.Claims.ClaimTypes.Role) && c.Value == "Admin")));

    options.AddPolicy("PremiumOnly", policy => policy.RequireAssertion(context =>
        context.User.IsInRole("Premium") ||
        context.User.HasClaim(c => (c.Type == "roles" || c.Type == "role" || c.Type == System.Security.Claims.ClaimTypes.Role) && c.Value == "Premium")));
});

var app = builder.Build();

// Apply pending database migrations automatically
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<TrainingService.Infrastructure.Persistence.TrainingProgramDbContext>();

    db.Database.Migrate();
}

// Global error handling
app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Exercise endpoints
app.MapExerciseEndpoints();

// Training Program endpoints
app.MapCreateTrainingProgramEndPoint();

// Workout endpoints
app.MapCreateWorkoutEndPoint();

// Program Workout endpoints
app.MapCreateProgramWorkoutEndPoint();
app.MapTrainingProgramEndpoints();
app.MapGetActiveProgramWorkoutsEndpoint();

// Workout session endpoints
app.MapWorkoutSessionEndpoints();

app.Run();
