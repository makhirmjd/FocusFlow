using FocusFlow.Core.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FocusFlow.Infrastructure.Persistence;

/// <summary>
/// Factory used by EF Core tools to create DbContext at design time
/// (for migrations and database updates).
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<FocusFlowDbContext>
{
    public FocusFlowDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FocusFlowDbContext>();

        // Use the centralized connection string (SQLite by default)
        optionsBuilder.UseSqlite(ConnectionStrings.Sqlite);

        // Provide a dummy ICurrentUserService (since tooling doesn't need it)
        var currentUser = new DesignTimeCurrentUserService();

        return new FocusFlowDbContext(optionsBuilder.Options, currentUser);
    }

    private class DesignTimeCurrentUserService : ICurrentUserService
    {
        public string? UserId => "system";
        public string? DisplayName => "DesignTimeUser";
    }
}
