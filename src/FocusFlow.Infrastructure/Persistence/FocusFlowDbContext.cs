using FocusFlow.Core.Application.Abstractions;
using FocusFlow.Core.Domain;
using FocusFlow.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for FocusFlow.
/// Handles persistence of domain entities and audit fields.
/// </summary>
public class FocusFlowDbContext(DbContextOptions<FocusFlowDbContext> options, ICurrentUserService currentUser) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Subtask> Subtasks => Set<Subtask>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<UserAssignment> UserAssignments => Set<UserAssignment>();

    /// <summary>
    /// Apply audit information automatically.
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var user = currentUser.DisplayName ?? currentUser.UserId ?? "system";

        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseAuditableEntity<Guid> &&
                        (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseAuditableEntity<Guid>)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.TouchCreated(user);
            }
            else if (entry.State == EntityState.Modified)
            {
                entity.TouchUpdated(user);
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Project <-> Tag many-to-many
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Tags)
            .WithMany(t => t.Projects)
            .UsingEntity<Dictionary<string, object>>(
                "ProjectTag", // join table name
                j => j.HasOne<Tag>().WithMany().HasForeignKey("TagId"),
                j => j.HasOne<Project>().WithMany().HasForeignKey("ProjectId"));

        // TaskItem <-> Tag many-to-many
        modelBuilder.Entity<TaskItem>()
            .HasMany(t => t.Tags)
            .WithMany(tg => tg.Tasks)
            .UsingEntity<Dictionary<string, object>>(
                "TaskItemTag", // join table name
                j => j.HasOne<Tag>().WithMany().HasForeignKey("TagId"),
                j => j.HasOne<TaskItem>().WithMany().HasForeignKey("TaskItemId"));
    }
}
