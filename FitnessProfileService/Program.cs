using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Features.Common;
using FitnessProfileService.Features.CompleteFitnessOnboarding.Endpoints;
using FitnessProfileService.Features.CompleteFitnessOnboarding.Validators;
using FitnessProfileService.Features.DeleteBodyMeasurement.Delete;
using FitnessProfileService.Features.FitnessAssessment.Common.Services;
using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Endpoints;
using FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.Endpoints;
using FitnessProfileService.Features.RecordBodyMeasurements.Endpoints;
using FitnessProfileService.Features.ReviewBodyMeasurements.Endpoints;
using FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.Endpoints;
using FitnessProfileService.Infrastructure.Persistence;
using FitnessProfileService.Infrastructure.Repositories;
using FitnessProfileService.Messaging;
using FitnessProfileService.Messaging.Configurations;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
//swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddDbContext<ProfileDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddValidatorsFromAssembly(
    typeof(CompleteFitnessOnboardingOrchestratorValidator).Assembly);
builder.Services.AddScoped( typeof(IGenericRepository<>),typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork,UnitOfWork>( );
builder.Services.AddScoped<IFitnessAssessmentCalculator,FitnessAssessmentCalculator>( );
// MediatR
builder.Services.AddMediatR(typeof(Program).Assembly);

// Messaging
builder.Services.AddMessaging(builder.Configuration);

//Auth
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:SecretKey"]!
                ))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");
CompleteFitnessOnboardingEndpoint.MapPostCancelEnrollmentEndpoint(app);
RecordBodyMeasurementEndpoint.MapPostRecordBodyMeasurementEndpoint(app);
GetBodyMeasurementsEndpoint.MapGetBodyMeasurementsEndpoint(app);
DeleteBodyMeasurementEndpoint.MapDeleteBodyMeasurement(app);
GetBodyMetricsEndpoint.MapGetBodyMetricsEndpoint(app);
GetEnergyExpenditureEndpoint.MapGetEnergyExpenditureEndpoint(app);
GetUserTrainingProfileEndpoint.MapGetUserTrainingProfileEndpoint(app);
app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
