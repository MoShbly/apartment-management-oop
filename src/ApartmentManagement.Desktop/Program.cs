using System.Globalization;

using ApartmentManagement.AI;
using ApartmentManagement.AI.Models;
using ApartmentManagement.Application;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Infrastructure;
using ApartmentManagement.Infrastructure.Persistence;

using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// Not: Bu namespace içinde "Application" adı ApartmentManagement.Application katmanını gösterir;
// WinForms Application sınıfı için her yerde System.Windows.Forms.Application yazılır.
namespace ApartmentManagement.Desktop;

/// <summary>
/// Composition root: tüm katmanlar (Application, Infrastructure, AI) YALNIZCA burada birbirine bağlanır.
/// Formlar somut sınıfları değil, Application arayüzlerini (IApartmentService vb.) kullanır.
/// </summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Genel hata yakalayıcılar: yakalanmamış bir hata uygulamayı sessizce kapatmasın.
        System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, e) => UiErrorHandler.Show(null, e.Exception, "UI iş parçacığı hatası");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            HandleFatal("Yakalanmamış hata", e.ExceptionObject as Exception ?? new InvalidOperationException("Bilinmeyen hata"));
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            AppLog.Error("Gözlemlenmeyen Task hatası", e.Exception);
            e.SetObserved();
        };

        ApplicationConfiguration.Initialize();

        ServiceProvider provider;
        string databasePath;
        try
        {
            provider = BuildServices(out databasePath);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException)
        {
            var logFile = AppLog.Error("Yapılandırma hatası", ex);
            MessageBox.Show(
                $"Uygulama ayarları okunamadı (appsettings.json). Lütfen ayar dosyasını kontrol edin.{Environment.NewLine}{Environment.NewLine}Ayrıntılar: {logFile}",
                "Başlatma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        using (provider)
        {
            var runner = new ServiceRunner(provider.GetRequiredService<IServiceScopeFactory>());
            if (!InitializeDatabase(runner, databasePath))
            {
                return;
            }

            AppLog.Info($"Uygulama başlatıldı. Veritabanı: {databasePath}");
            System.Windows.Forms.Application.Run(new MainForm(runner, databasePath));
        }
    }

    private static ServiceProvider BuildServices(out string databasePath)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            databasePath = DatabasePaths.GetDefaultDatabasePath();
            connectionString = DatabasePaths.GetDefaultConnectionString();
        }
        else
        {
            databasePath = new SqliteConnectionStringBuilder(connectionString).DataSource;
        }

        var aiOptions = new AiOptions();
        var modelDirectory = configuration["Ai:ModelDirectory"];
        if (!string.IsNullOrWhiteSpace(modelDirectory))
        {
            aiOptions.ModelDirectory = modelDirectory;
        }

        var threshold = configuration["Ai:LowConfidenceThreshold"];
        if (!string.IsNullOrWhiteSpace(threshold))
        {
            aiOptions.LowConfidenceThreshold = float.Parse(threshold, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(connectionString);
        services.AddAiClassification(aiOptions);

        // ValidateScopes: Scoped servislerin (DbContext) yanlışlıkla kök kapsamdan alınmasını engeller.
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    /// <summary>
    /// Migration'ları uygular ve veritabanı boşsa örnek verileri ekler.
    /// Burada henüz hiçbir form/kontrol oluşturulmadığı için SynchronizationContext yoktur;
    /// bu yüzden GetAwaiter().GetResult() ile beklemek kilitlenmeye (deadlock) yol açmaz.
    /// </summary>
    private static bool InitializeDatabase(ServiceRunner runner, string databasePath)
    {
        try
        {
            runner.RunAsync<DatabaseInitializer, bool>(initializer => initializer.InitializeAsync(seedSampleData: true))
                .GetAwaiter()
                .GetResult();
            return true;
        }
        catch (Exception ex)
        {
            var logFile = AppLog.Error("Veritabanı başlatma hatası", ex);
            MessageBox.Show(
                "Veritabanı hazırlanamadı; uygulama başlatılamıyor." + Environment.NewLine + Environment.NewLine
                + $"Veritabanı dosyası: {databasePath}" + Environment.NewLine
                + "Dosyanın başka bir program tarafından kilitlenmediğinden ve klasöre yazma izniniz olduğundan emin olun."
                + Environment.NewLine + Environment.NewLine + $"Teknik ayrıntılar: {logFile}",
                "Başlatma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }

    private static void HandleFatal(string context, Exception exception)
    {
        var logFile = AppLog.Error(context, exception);
        UiErrorHandler.ShowUnexpected(null, logFile);
    }
}
