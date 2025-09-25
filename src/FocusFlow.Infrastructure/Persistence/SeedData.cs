using FocusFlow.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Infrastructure.Persistence;

/// <summary>
/// Seeds initial data for development/testing.
/// Call once after database creation.
/// </summary>
public class SeedData
{
    public static async Task InitializeAsync(FocusFlowDbContext context, CancellationToken ct = default)
    {
        // 🚦 Guard: seed only if there are no projects yet
        if (await context.Projects.AsNoTracking().AnyAsync(ct))
            return;

        // Tags
        var urgent = new Tag("Urgent", "#FF0000");
        var backend = new Tag("Backend", "#007ACC");
        var frontend = new Tag("Frontend", "#00A884");

        // Project 1
        var project1 = new Project("FocusFlow Mobile App", "Mobile productivity application");
        var task1 = new TaskItem("Set up project structure");
        var task2 = new TaskItem("Implement authentication", DateTimeOffset.UtcNow.AddDays(7));
        var subtask1 = new Subtask("Login screen UI", task2.Id);
        var subtask2 = new Subtask("API integration", task2.Id);
        task2.AddSubtask(subtask1);
        task2.AddSubtask(subtask2);
        project1.AddTask(task1);
        project1.AddTask(task2);
        project1.AddTag(frontend);

        // Project 2
        var project2 = new Project("Backend API", "Supports FocusFlow Mobile");
        var task3 = new TaskItem("Design database schema");
        var task4 = new TaskItem("Implement REST endpoints", DateTimeOffset.UtcNow.AddDays(10));
        project2.AddTask(task3);
        project2.AddTask(task4);
        project2.AddTag(backend);
        project2.AddTag(urgent);

        await context.Tags.AddRangeAsync([urgent, backend, frontend], ct);
        await context.Projects.AddRangeAsync([project1, project2], ct);

        await context.SaveChangesAsync(ct);
    }
}
