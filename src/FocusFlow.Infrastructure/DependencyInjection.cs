using FocusFlow.Core.Application.Abstractions;
using FocusFlow.Core.Application.Interfaces;
using FocusFlow.Infrastructure.Identity;
using FocusFlow.Infrastructure.Persistence;
using FocusFlow.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FocusFlow.Infrastructure;

/// <summary>
/// Extension methods for registering Infrastructure services into DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        bool useSqlite = true)
    {
        if (useSqlite)
        {
            services.AddDbContext<FocusFlowDbContext>(options =>
                options.UseSqlite(connectionString));
        }
        else
        {
            services.AddDbContext<FocusFlowDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        // Register user service
        services.AddScoped<ICurrentUserService, FakeCurrentUserService>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // If you want to expose repositories individually too (optional)
        services.AddScoped<IProjectRepository, ProjectRepository>();

        return services;
    }
}
