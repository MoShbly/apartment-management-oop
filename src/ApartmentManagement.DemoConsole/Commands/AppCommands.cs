using System.Globalization;
using System.Text;

using ApartmentManagement.AI.Models;
using ApartmentManagement.AI.Training;
using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Infrastructure.Persistence;

namespace ApartmentManagement.DemoConsole.Commands;

/// <summary>
/// Konsol komutları. Her komut yalnızca Application servislerini (arayüzleri) kullanır;
/// veritabanı sorgusu veya iş kuralı burada yazılmaz. Her servis çağrısı <see cref="ServiceRunner"/>
/// ile kendi kapsamında (scope) çalışır.
/// </summary>
public sealed class AppCommands
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    private readonly ServiceRunner _runner;
    private readonly string _databasePath;
    private readonly string _modelDirectory;

    public AppCommands(ServiceRunner runner, string databasePath, string modelDirectory)
    {
        _runner = runner;
        _databasePath = databasePath;
        _modelDirectory = modelDirectory;
    }

    /// <summary>Migration'ları uygular ve (boşsa) örnek verileri ekler. Tekrar çağrılması güvenlidir.</summary>
    public Task<bool> EnsureDatabaseAsync() =>
        _runner.RunAsync<DatabaseInitializer, bool>(initializer => initializer.InitializeAsync(seedSampleData: true));

    public async Task InitAsync()
    {
        var seeded = await EnsureDatabaseAsync();
        ConsoleOutput.Title("Veritabanı hazırlama");
        ConsoleOutput.Info($"Veritabanı dosyası : {_databasePath}");
        ConsoleOutput.Info("Migration'lar      : uygulandı (güncel)");
        ConsoleOutput.Info(seeded
            ? "Örnek veri         : eklendi (veritabanı boştu)"
            : "Örnek veri         : eklenmedi (veritabanında zaten kayıt var)");

        var summary = await _runner.RunAsync<IDashboardService, DashboardSummaryDto>(s => s.GetSummaryAsync());
        ConsoleOutput.Info($"Kayıt sayıları     : {summary.TotalApartments} daire, {summary.TotalResidents} sakin, {summary.TotalRequests} talep");
        ConsoleOutput.Success("Veritabanı kullanıma hazır.");
    }

    public async Task DashboardAsync()
    {
        var s = await _runner.RunAsync<IDashboardService, DashboardSummaryDto>(service => service.GetSummaryAsync());
        ConsoleOutput.Title("Gösterge Paneli");
        ConsoleOutput.Table(
            ["Gösterge", "Değer"],
            [
                ["Toplam daire", Num(s.TotalApartments)],
                ["Toplam sakin", Num(s.TotalResidents)],
                ["Toplam talep", Num(s.TotalRequests)],
                ["Açık talep (Beklemede + İşlemde)", Num(s.OpenRequests)],
                ["Beklemede", Num(s.PendingRequests)],
                ["İşlemde", Num(s.InProgressRequests)],
                ["Tamamlandı", Num(s.CompletedRequests)],
                ["Açık yüksek öncelikli", Num(s.HighPriorityRequests)]
            ]);
    }

    public async Task ApartmentsAsync(string? search)
    {
        var apartments = await _runner.RunAsync<IApartmentService, IReadOnlyList<ApartmentDto>>(s => s.SearchAsync(search));
        ConsoleOutput.Title($"Daireler ({apartments.Count})");
        ConsoleOutput.Table(
            ["Id", "Daire No", "Kat", "Durum", "Sakin", "Kayıt Tarihi"],
            apartments.Select(a => (IReadOnlyList<string>)
                [Num(a.Id), a.ApartmentNumber, Num(a.Floor), a.StatusDisplay, Num(a.ResidentCount), ConsoleOutput.Date(a.CreatedAt)]));
    }

    public async Task ResidentsAsync(string? search)
    {
        var residents = await _runner.RunAsync<IResidentService, IReadOnlyList<ResidentDto>>(s => s.SearchAsync(search));
        ConsoleOutput.Title($"Sakinler ({residents.Count})");
        ConsoleOutput.Table(
            ["Id", "Ad Soyad", "Telefon", "E-posta", "Daire"],
            residents.Select(r => (IReadOnlyList<string>)
                [Num(r.Id), r.FullName, r.PhoneNumber, r.Email ?? "-", r.ApartmentNumber]));
    }

    public async Task RequestsAsync(RequestFilterDto filter)
    {
        var requests = await _runner.RunAsync<IMaintenanceRequestService, IReadOnlyList<MaintenanceRequestDto>>(
            s => s.FilterAsync(filter));
        ConsoleOutput.Title($"Arıza Talepleri ({requests.Count})");
        if (filter != new RequestFilterDto())
        {
            ConsoleOutput.Info($"Filtre: kategori={filter.Category?.ToDisplayName() ?? "tümü"}, "
                + $"öncelik={filter.Priority?.ToDisplayName() ?? "tümü"}, durum={filter.Status?.ToDisplayName() ?? "tümü"}, "
                + $"arama='{filter.SearchText ?? ""}'");
        }

        ConsoleOutput.Table(
            ["Id", "Başlık", "Kategori", "Öncelik", "Durum", "Sakin", "Daire", "AI Önerisi", "Değiştirildi"],
            requests.Select(r => (IReadOnlyList<string>)
            [
                Num(r.Id),
                Shorten(r.Title, 30),
                r.CategoryDisplay,
                r.PriorityDisplay,
                r.StatusDisplay,
                r.ResidentFullName,
                r.ApartmentNumber,
                r.AiSuggestedCategoryDisplay is null
                    ? "-"
                    : $"{r.AiSuggestedCategoryDisplay} ({ConsoleOutput.Percent(r.AiConfidence ?? 0)})",
                r.AiSuggestedCategory is null ? "-" : (r.IsAiSuggestionOverridden ? "Evet" : "Hayır")
            ]));
    }

    public async Task ContactsAsync(string? search)
    {
        var contacts = await _runner.RunAsync<IContactDirectoryService, IReadOnlyList<PersonDto>>(s => s.SearchAsync(search));
        ConsoleOutput.Title($"İletişim Rehberi ({contacts.Count})");
        ConsoleOutput.Info("Rol sütunu, her kişi için Person.GetRoleDescription() çağrısından gelir (polimorfizm).");
        ConsoleOutput.Table(
            ["Ad Soyad", "Rol", "Telefon", "E-posta", "Daire"],
            contacts.Select(p => (IReadOnlyList<string>)
                [p.FullName, p.Role, p.Phone, p.Email ?? "-", p.ApartmentNumber ?? "-"]));
    }

    public async Task ClassifyAsync(string text)
    {
        ConsoleOutput.Info("Yapay zekâ modeli hazırlanıyor (ilk çalıştırmada model eğitilebilir, birkaç saniye sürebilir)...");
        var result = await _runner.RunAsync<IMaintenanceRequestService, ClassificationResult>(
            s => s.SuggestClassificationAsync(text));
        PrintClassification(text, result);
    }

    public static void PrintClassification(string text, ClassificationResult result)
    {
        ConsoleOutput.Title("Yapay Zekâ Sınıflandırma Önerisi");
        ConsoleOutput.Info($"Metin             : {text}");
        ConsoleOutput.Info($"Tahmin (kategori) : {result.PredictedCategory.ToDisplayName()} ({result.PredictedCategory})");
        ConsoleOutput.Info($"Güven             : {ConsoleOutput.Percent(result.CategoryConfidence)}");
        ConsoleOutput.Info($"Önerilen öncelik  : {result.SuggestedPriority.ToDisplayName()} (güven {ConsoleOutput.Percent(result.PriorityConfidence)})");
        ConsoleOutput.Info($"Açıklama          : {result.Explanation}");
        ConsoleOutput.Info("En yüksek 3 skor  :");
        foreach (var (category, score) in result.CategoryScores.OrderByDescending(p => p.Value).Take(3))
        {
            ConsoleOutput.Info($"    {category.ToDisplayName(),-12} {ConsoleOutput.Percent(score)}");
        }

        if (result.IsLowConfidence)
        {
            ConsoleOutput.Warning("Güven düşük: öneriyi kontrol edip gerekirse kategoriyi elle seçin.");
        }
    }

    public async Task TrainAsync()
    {
        ConsoleOutput.Info($"Modeller yeniden eğitiliyor (klasör: {_modelDirectory})...");
        var report = await _runner.RunAsync<IModelTrainingService, ModelTrainingReport>(s => s.RetrainAsync());

        ConsoleOutput.Title("Model Eğitim Raporu");
        ConsoleOutput.Info($"Toplam örnek      : {report.TotalSamples}");
        ConsoleOutput.Info($"Eğitim zamanı     : {ConsoleOutput.Date(report.TrainedAtUtc)}");
        ConsoleOutput.Info($"Veri seti SHA-256 : {report.DatasetSha256[..Math.Min(16, report.DatasetSha256.Length)]}...");
        PrintMetrics("Kategori modeli", report.CategoryMetrics);
        PrintMetrics("Öncelik modeli", report.PriorityMetrics);
    }

    public async Task ReportAsync()
    {
        var report = await _runner.RunAsync<IReportService, RequestReportDto>(s => s.GetRequestReportAsync());

        ConsoleOutput.Title($"Talep Raporu (toplam {report.TotalRequests} talep, {ConsoleOutput.Date(report.GeneratedAt)})");
        PrintRows("Kategoriye göre", report.CategoryRows);
        PrintRows("Önceliğe göre", report.PriorityRows);
        PrintRows("Duruma göre", report.StatusRows);

        ConsoleOutput.Section("Yapay zekâ önerileri");
        ConsoleOutput.Info($"Öneri alınan talep : {report.AiSuggestedCount}");
        ConsoleOutput.Info($"Öneri değiştirilen : {report.AiOverriddenCount}");
        ConsoleOutput.Info(report.AiAcceptanceRate is { } rate
            ? $"Kabul oranı        : {ConsoleOutput.Percent(rate)}"
            : "Kabul oranı        : - (henüz öneri alınan talep yok)");

        ConsoleOutput.Section($"Açık ve yüksek öncelikli talepler ({report.OpenHighPriority.Count})");
        ConsoleOutput.Table(
            ["Id", "Başlık", "Kategori", "Durum", "Daire", "Oluşturma"],
            report.OpenHighPriority.Select(r => (IReadOnlyList<string>)
                [Num(r.Id), r.Title, r.CategoryDisplay, r.StatusDisplay, r.ApartmentNumber, ConsoleOutput.Date(r.CreatedAt)]));
    }

    public async Task ExportCsvAsync(string path, RequestFilterDto? filter)
    {
        var csv = await _runner.RunAsync<IReportService, string>(s => s.ExportRequestsCsvAsync(filter));
        var fullPath = Path.GetFullPath(path);
        var folder = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        // UTF-8 + BOM: Excel Türkçe karakterleri (ş, ğ, İ) ancak BOM varsa doğru gösterir.
        await File.WriteAllTextAsync(fullPath, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        var rowCount = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length - 1;
        ConsoleOutput.Success($"{rowCount} talep CSV olarak dışa aktarıldı: {fullPath}");
    }

    private static void PrintMetrics(string title, ModelMetrics metrics)
    {
        ConsoleOutput.Section($"{title} ({metrics.Algorithm})");
        ConsoleOutput.Info($"Eğitim/Test örnek : {metrics.TrainCount} / {metrics.TestCount}");
        ConsoleOutput.Info($"MicroAccuracy     : {ConsoleOutput.Percent(metrics.MicroAccuracy)}");
        ConsoleOutput.Info($"MacroAccuracy     : {ConsoleOutput.Percent(metrics.MacroAccuracy)}");
        ConsoleOutput.Info($"LogLoss           : {metrics.LogLoss.ToString("0.000", Turkish)}");
        ConsoleOutput.Table(
            ["Sınıf", "Kesinlik", "Duyarlılık", "Test adedi"],
            metrics.PerClass.Select(c => (IReadOnlyList<string>)
                [c.Label, ConsoleOutput.Percent(c.Precision), ConsoleOutput.Percent(c.Recall), Num(c.TestCount)]));
        ConsoleOutput.Info("Karışıklık matrisi (confusion matrix):");
        ConsoleOutput.Info(metrics.ConfusionMatrixText);
    }

    private static void PrintRows(string title, IReadOnlyList<ReportRowDto> rows)
    {
        ConsoleOutput.Section(title);
        ConsoleOutput.Table(
            ["Grup", "Adet", "Yüzde"],
            rows.Select(r => (IReadOnlyList<string>)[r.Label, Num(r.Count), "%" + r.Percentage.ToString("0.0", Turkish)]));
    }

    private static string Num(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Shorten(string text, int max) => text.Length <= max ? text : text[..(max - 1)] + "…";
}
