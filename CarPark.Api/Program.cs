// Program.cs - application entry point
// This file configures services, middleware, and starts the web host.
// For learning: think of this as the "composition root" where we wire dependencies together.

using CarPark.Api.Data;
using CarPark.Api.Infrastructure.Middleware;
using CarPark.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register the EF Core DbContext with SQL Server provider.
// The connection string is read from configuration (appsettings.json / env vars).
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    // Replace with your SQL Server connection string in appsettings.Development.json
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

// Register the parking service. Prefer interfaces for testability.
builder.Services.AddScoped<IParkingService, ParkingService>();

// Register MVC controllers (we are using attribute-routed controllers).
builder.Services.AddControllers();

// Swagger / OpenAPI for interactive testing (development only).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger UI in development so developers/testers can call endpoints easily.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Important middleware ordering:
// - HTTPS Redirection should be early.
// - Exception mapping middleware should run before controllers to catch exceptions.
app.UseHttpsRedirection();
app.UseDomainExceptionMapping();

// Map attribute-routed controllers to endpoints.
app.MapControllers();

app.Run();
