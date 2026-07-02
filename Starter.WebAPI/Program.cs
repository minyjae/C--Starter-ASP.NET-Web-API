using Starter.Application;
using Starter.Infrastructure;
using Starter.WebAPI.Middleware;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Starter.Infrastructure.Data;
using Starter.Domain.Entities;
using Starter.Domain.Enums;
using Starter.Application.Interfaces;

// Load .env file — NoClobber means existing OS env vars take precedence
DotNetEnv.Env.NoClobber().Load();

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? throw new InvalidOperationException("JWT_SECRET is not set in .env");

var builder = WebApplication.CreateBuilder(args);

// ── Layer registrations ──────────────────────────────────────────────────────
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// ── Controllers ──────────────────────────────────────────────────────────────
// Serialize enums as strings instead of integers in JSON responses
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── CORS ─────────────────────────────────────────────────────────────────────
var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(frontendUrl)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ── JWT Authentication ────────────────────────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer   = false,
            ValidateAudience = false,
            RoleClaimType    = "role"  // matches the "role" claim written by JwtService
        };
    });

var app = builder.Build();

// ── Auto-migrate + seed admin on startup ────────────────────────────────────
var adminUsername = Environment.GetEnvironmentVariable("ADMIN_USERNAME") ?? "admin";
var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")
    ?? throw new InvalidOperationException("ADMIN_PASSWORD is not set in .env");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Users.Any(u => u.Role == UserRole.Admin))
    {
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var admin  = User.Register(adminUsername, hasher.Hash(adminPassword), UserRole.Admin);
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

// ── Middleware pipeline ───────────────────────────────────────────────────────
// ExceptionHandlingMiddleware must come first so it wraps all downstream errors
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://+:{port}");
