using FocusFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddDbContext<FocusFlowDbContext>(options =>
    options.UseSqlite(ConnectionStrings.Sqlite));

var provider = services.BuildServiceProvider();

using var scope = provider.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<FocusFlowDbContext>();

await context.Database.MigrateAsync();                 // apply migrations
await SeedData.InitializeAsync(context);               // will only seed if empty

Console.WriteLine("Database migrated and (if empty) seeded.");
