using IdentityService.DataAccess.Context;
using IdentityService.DataAccess.Seeding;
using IdentityService.DependencyInjection;
using IdentityService.Features.Login.Endpoints;
using IdentityService.Features.Register.Endpoints;
using IdentityService.Features.VerifyEmail.Endpoints;
using IdentityService.Messaging;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddIdentityService(builder.Configuration);
builder.Services.AddRegistrationMessaging(builder.Configuration);

var app = builder.Build();

// Initialize Database and Roles
//await using (var scope = app.Services.CreateAsyncScope())
//{
//    await IdentitySeeder.InitializeAsync(
//        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(),
//        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(),
//        builder.Configuration.GetValue<bool>(
//            "Database:ApplyMigrationsOnStartup"));
//}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json", "Identity Service v1");
    });
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Endpoints
app.MapRegisterEndpoint();
app.MapVerifyEmailEndpoint();
app.MapLoginEndpoint();
app.MapRefreshEndpoint();

app.Run();