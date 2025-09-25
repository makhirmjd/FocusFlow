using FocusFlow.Core.Application.Services;
using FocusFlow.Infrastructure;
using FocusFlow.Infrastructure.Persistence;
using FocusFlow.Mobile.Services;
using FocusFlow.Mobile.ViewModels;
using FocusFlow.Mobile.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FocusFlow.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            ConfigureServices(builder.Services);

            return builder.Build();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // SQLite path for mobile
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "focusflow.db");

            // Infrastructure + EF Core
            services.AddInfrastructure($"Data Source={dbPath}", useSqlite: true);

            // Services + ViewModels
            services.AddScoped<ProjectQueryService>();
            services.AddScoped<ProjectsViewModel>();
            services.AddScoped<INavigationService, ShellNavigationService>();

            // Ensure migrations + seed run on app startup
            using (var scope = services.BuildServiceProvider().CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<FocusFlowDbContext>();
                context.Database.Migrate();
                SeedData.InitializeAsync(context).Wait();
            }

            services.AddScoped<AppShell>();
            services.AddScoped<ProjectsPage>();
        }
    }
}
