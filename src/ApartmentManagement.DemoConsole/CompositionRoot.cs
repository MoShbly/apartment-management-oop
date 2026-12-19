using System.Globalization;

using ApartmentManagement.AI;
using ApartmentManagement.AI.Models;
using ApartmentManagement.Application;
using ApartmentManagement.Infrastructure;
using ApartmentManagement.Infrastructure.Persistence;

using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.DemoConsole;

/// <summary>
/// Composition root: tüm katmanların "arayüz → sınıf" kayıtları YALNIZCA burada birleştirilir.
/// Öncelik sırası: komut satırı (--db, --models) &gt; appsettings.json &gt; varsayılanlar.
/// </summary>
public static class CompositionRoot
{
    public static ServiceProvider Build(ConsoleOptions options, out string databasePath, out string modelDirectory)
    {
        ArgumentNullException.ThrowIfNull(options);

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var connectionString = ResolveConnectionString(options, configuration, out databasePath);
        var aiOptions = ResolveAiOptions(options, configuration);
        modelDirectory = aiOptions.ModelDirectory;

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(connectionString);
        services.AddAiClassification(aiOptions);

        // ValidateScopes: Scoped bir servisin yanlışlıkla kök kapsamdan çözülmesini engeller.
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    private static string ResolveConnectionString(ConsoleOptions options, IConfiguration configuration, out string databasePath)
    {
        if (!string.IsNullOrWhiteSpace(options.DatabasePath))
        {
            databasePath = Path.GetFullPath(options.DatabasePath);
            var folder = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return DatabasePaths.BuildConnectionString(databasePath);
        }

        var configured = configuration.GetConnectionString("Default");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            databasePath = new SqliteConnectionStringBuilder(configured).DataSource;
            return configured;
        }

        databasePath = DatabasePaths.GetDefaultDatabasePath();
        return DatabasePaths.GetDefaultConnectionString();
    }

    private static AiOptions ResolveAiOptions(ConsoleOptions options, IConfiguration configuration)
    {
        var aiOptions = new AiOptions();

        var modelDirectory = options.ModelDirectory ?? configuration["Ai:ModelDirectory"];
        if (!string.IsNullOrWhiteSpace(modelDirectory))
        {
            aiOptions.ModelDirectory = Path.GetFullPath(modelDirectory);
        }

        var threshold = configuration["Ai:LowConfidenceThreshold"];
        if (!string.IsNullOrWhiteSpace(threshold))
        {
            if (!float.TryParse(threshold, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                throw new UsageException("appsettings.json içindeki Ai:LowConfidenceThreshold sayı olmalıdır (örn. 0.5).");
            }

            aiOptions.LowConfidenceThreshold = value;
        }

        return aiOptions;
    }
}
