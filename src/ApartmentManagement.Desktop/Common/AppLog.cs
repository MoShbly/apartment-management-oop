using System.IO;
using System.Text;

namespace ApartmentManagement.Desktop.Common;

/// <summary>
/// Basit dosya günlüğü: beklenmeyen hataların teknik ayrıntıları kullanıcıya gösterilmez,
/// %LOCALAPPDATA%\ApartmentManagement\logs\desktop-yyyyMMdd.log dosyasına yazılır.
/// </summary>
public static class AppLog
{
    private static readonly object Sync = new();

    /// <summary>Günlük klasörü.</summary>
    public static string LogDirectory { get; } = GetLogDirectory();

    private static string GetLogDirectory()
    {
        // İzole Windows denemeleri uygulamanın normal günlüklerine dokunmaz.
        var configured = Environment.GetEnvironmentVariable("APARTMENTMANAGEMENT_LOG_DIRECTORY");
        return string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ApartmentManagement", "logs")
            : configured;
    }

    /// <summary>Bugünün günlük dosyası.</summary>
    public static string CurrentLogFile => Path.Combine(LogDirectory, $"desktop-{DateTime.Now:yyyyMMdd}.log");

    public static void Info(string message) => Write("BİLGİ", message);

    /// <summary>Hatayı yazar ve günlük dosyasının yolunu döndürür (kullanıcıya gösterilebilir).</summary>
    public static string Error(string context, Exception exception)
    {
        Write("HATA", $"{context}{Environment.NewLine}{exception}");
        return CurrentLogFile;
    }

    private static void Write(string level, string message)
    {
        try
        {
            lock (Sync)
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(
                    CurrentLogFile,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level}: {message}{Environment.NewLine}",
                    Encoding.UTF8);
            }
        }
        catch (IOException)
        {
            // Günlük yazılamaması uygulamayı çökertmemelidir.
        }
        catch (UnauthorizedAccessException)
        {
            // Günlük klasörüne yazma izni yoksa sessizce geçilir.
        }
    }
}
