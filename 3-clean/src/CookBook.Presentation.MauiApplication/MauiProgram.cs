using System.Runtime.CompilerServices;
using CommunityToolkit.Maui;
using CookBook.Application;
using CookBook.Application.ExternalInterfaces;
using CookBook.Infrastructure;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using InputKit.Handlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CookBook.Presentation.MauiApplication;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("icomoon.ttf", "CookBookIcons");
            })
            .ConfigureMauiHandlers(handlers =>
            {
                handlers.AddInputKitHandlers();
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // The settings are a part of the assembly. A phone has no folder of the application with ordinary files.
        using var settings = typeof(MauiProgram).Assembly.GetManifestResourceStream("appsettings.json")!;
        builder.Configuration.AddJsonStream(settings);

        var options = GetDALOptions(builder.Configuration);
        
        builder.Services
            .AddAppServices()
            .AddApplicationServices()
            .AddInfraServices(options);
        
        var app = builder.Build();
        RegisterRouting(app.Services.GetRequiredService<INavigationService>());
        
        using var scope = app.Services.CreateScope();
        MigrateDb(scope.ServiceProvider.GetRequiredService<IDbMigrator>());

        if (options.SeedDemoData)
        {
            SeedDb(scope.ServiceProvider.GetRequiredService<IDbSeeder>());
        }
        
        return app;
    }
    
    private static void RegisterRouting(INavigationService navigationService)
    {
        foreach (var route in navigationService.Routes)
        {
            Routing.RegisterRoute(route.Route, route.ViewType);
        }
    }
    
    private static DbOptions GetDALOptions(IConfiguration configuration)
    {
        var dbSection = configuration.GetSection("CookBook:DB");
        DbOptions dalOptions = new()
        {
            DatabaseDirectory = GetDatabaseDirectory(),
            DatabaseName = dbSection["DatabaseName"] ?? "cookbook.db",
            SeedDemoData = TryParseBool(dbSection["SeedDemoData"]),
            RecreateDatabaseEachTime = TryParseBool(dbSection["RecreateDatabaseEachTime"])
        };
        return dalOptions;
    }

    // Debug: next to the source code, where it is easy to find and version 3 shares it with the Web API.
    // Release: a folder of the user, because the source code is not on the computer of the user.
    private static string GetDatabaseDirectory([CallerFilePath] string sourceFilePath = "")
    {
#if DEBUG && !ANDROID && !IOS
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(sourceFilePath)!, "../CookBook.Infrastructure"));
#else
        return Directory.CreateDirectory(FileSystem.AppDataDirectory).FullName;
#endif
    }

    private static bool TryParseBool(string? value) => bool.TryParse(value, out var parsed) && parsed;
    
    private static void MigrateDb(IDbMigrator migrator) => migrator.Migrate();
    private static void SeedDb(IDbSeeder dbSeeder) => dbSeeder.Seed();
}
