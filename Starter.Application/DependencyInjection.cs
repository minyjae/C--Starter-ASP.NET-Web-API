namespace Starter.Application;

using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Starter.Application.Interfaces;
using Starter.Application.Services;
using Starter.Application.Validators;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();

        // Registers all FluentValidation validators found in this assembly
        services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

        return services;
    }
}
