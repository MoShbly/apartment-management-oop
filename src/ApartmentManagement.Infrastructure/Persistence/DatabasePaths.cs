using Microsoft.Data.Sqlite;

namespace ApartmentManagement.Infrastructure.Persistence;

/// <summary>
/// Varsayılan SQLite dosya konumu. Windows: %LOCALAPPDATA%\ApartmentManagement\apartment_management.db,
/// Linux: ~/.local/share/ApartmentManagement/apartment_management.db. Geçici klasör kullanılmaz.
/// </summary>
public static class DatabasePaths
{
    public const string ApplicationFolderName = "ApartmentManagement";
    public const string DatabaseFileName = "apartment_management.db";

    /// <summary>Veritabanı dosyasının tam yolunu döner; klasör yoksa oluşturur.</summary>
    public static string GetDefaultDatabasePath()
    {
        var baseFolder = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.Create);

        // Bazı ortamlarda (örn. HOME tanımsız) klasör boş gelebilir; uygulama klasörüne düşülür.
        if (string.IsNullOrWhiteSpace(baseFolder))
        {
            baseFolder = AppContext.BaseDirectory;
        }

        var folder = Path.Combine(baseFolder, ApplicationFolderName);
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, DatabaseFileName);
    }

    /// <summary>Varsayılan konumdaki veritabanı için bağlantı cümlesi.</summary>
    public static string GetDefaultConnectionString() => BuildConnectionString(GetDefaultDatabasePath());

    /// <summary>Verilen dosya yolu için yabancı anahtar denetimi açık bir bağlantı cümlesi oluşturur.</summary>
    public static string BuildConnectionString(string databaseFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databaseFilePath);

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = databaseFilePath,
            ForeignKeys = true
        };
        return builder.ToString();
    }
}