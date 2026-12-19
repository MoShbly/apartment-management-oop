using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.DemoConsole.Commands;

/// <summary>
/// Sunum için senaryolu uçtan uca gösterim: daire → sakin → AI önerisi → talep → durum geçişleri →
/// hatalı işlemler (Türkçe hata mesajları) → silme kuralları → temizlik.
/// Senaryo kendi kayıtlarını sonunda siler; bu yüzden tekrar tekrar çalıştırılabilir.
/// Her adım ayrı bir kapsamda (scope) çalışır (<see cref="ServiceRunner"/>).
/// </summary>
public sealed class DemoScenario
{
    /// <summary>Gösterim dairesinin numarası. Örnek verilerle çakışmaz.</summary>
    public const string DemoApartmentNumber = "DEMO-15";

    private const string DemoText = "15. katta asansör çalışmıyor ve kapısı açılmıyor.";

    private readonly ServiceRunner _runner;
    private int _step;

    public DemoScenario(ServiceRunner runner)
    {
        _runner = runner;
    }

    public async Task RunAsync()
    {
        ConsoleOutput.Title("Uçtan Uca Gösterim (demo)");
        await CleanupAsync(silentIfNothing: true); // önceki yarım kalmış çalıştırmadan kalan kayıtlar

        try
        {
            await RunStepsAsync();
        }
        finally
        {
            Step("Temizlik: gösterim kayıtları siliniyor");
            await CleanupAsync(silentIfNothing: false);
        }

        ConsoleOutput.Success("Gösterim tamamlandı. Komut tekrar çalıştırılabilir.");
    }

    private async Task RunStepsAsync()
    {
        Step("Yeni daire oluşturuluyor");
        var apartment = await _runner.RunAsync<IApartmentService, ApartmentDto>(
            s => s.CreateAsync(new CreateApartmentDto(DemoApartmentNumber.ToLowerInvariant(), 15)));
        ConsoleOutput.Success($"Daire oluşturuldu: Id={apartment.Id}, No={apartment.ApartmentNumber} "
            + $"(küçük harf girildi, büyük harfe çevrildi), Kat={apartment.Floor}, Durum={apartment.StatusDisplay}");

        Step("Daireye sakin ekleniyor");
        var resident = await _runner.RunAsync<IResidentService, ResidentDto>(s => s.CreateAsync(
            new CreateResidentDto("Deneme", "Sakin", "+90 555 000 99 99", "deneme.sakin@example.com", apartment.Id)));
        ConsoleOutput.Success($"Sakin eklendi: {resident.FullName}, Tel={resident.PhoneNumber} (telefon normalize edildi), Daire={resident.ApartmentNumber}");
        var refreshed = await _runner.RunAsync<IApartmentService, ApartmentDto>(s => s.GetByIdAsync(apartment.Id));
        ConsoleOutput.Info($"Daire durumu otomatik güncellendi: {apartment.StatusDisplay} → {refreshed.StatusDisplay}");

        Step("Geçersiz veri denemesi (yanlış telefon numarası)");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IResidentService, ResidentDto>(s => s.CreateAsync(
            new CreateResidentDto("Hatalı", "Telefon", "12345", null, apartment.Id))));

        Step("Yapay zekâdan kategori/öncelik önerisi isteniyor");
        ConsoleOutput.Info("(İlk çalıştırmada model eğitilebilir, birkaç saniye sürebilir.)");
        var suggestion = await _runner.RunAsync<IMaintenanceRequestService, ClassificationResult>(
            s => s.SuggestClassificationAsync(DemoText));
        AppCommands.PrintClassification(DemoText, suggestion);

        Step("Öneri kabul edilerek talep oluşturuluyor");
        var request = await _runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(s => s.CreateAsync(
            new CreateMaintenanceRequestDto(
                "Asansör arızası (demo)",
                DemoText,
                suggestion.PredictedCategory,
                suggestion.SuggestedPriority,
                resident.Id,
                AiSuggestedCategory: suggestion.PredictedCategory,
                AiConfidence: suggestion.CategoryConfidence)));
        ConsoleOutput.Success($"Talep oluşturuldu: Id={request.Id}, Kategori={request.CategoryDisplay}, Öncelik={request.PriorityDisplay}, "
            + $"Durum={request.StatusDisplay}, Daire={request.ApartmentNumber} (sakinin dairesinden türetildi)");
        ConsoleOutput.Info($"AI önerisi değiştirildi mi? {(request.IsAiSuggestionOverridden ? "Evet" : "Hayır (öneri kabul edildi)")}");
        PrintAllowed(request);

        Step("Durum geçişleri: Beklemede → İşlemde → Tamamlandı");
        foreach (var next in new[] { RequestStatus.InProgress, RequestStatus.Completed })
        {
            var before = request.StatusDisplay;
            request = await _runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(
                s => s.ChangeStatusAsync(request.Id, next));
            ConsoleOutput.Success($"Durum değişti: {before} → {request.StatusDisplay}");
            PrintAllowed(request);
        }

        Step("Kurala aykırı durum geçişi denemesi (Tamamlandı → Beklemede)");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(
            s => s.ChangeStatusAsync(request.Id, RequestStatus.Pending)));

        Step("Kapanmış talebi düzenleme denemesi");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(
            s => s.UpdateAsync(request.Id, new UpdateMaintenanceRequestDto(
                "Yeni başlık", DemoText, RequestCategory.Other, RequestPriority.Low))));

        Step("Aynı numarayla ikinci daire oluşturma denemesi");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IApartmentService, ApartmentDto>(
            s => s.CreateAsync(new CreateApartmentDto(DemoApartmentNumber, 3))));

        Step("Silme kuralları");
        ConsoleOutput.Info("a) Sakini olan daire silinmeye çalışılıyor:");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IApartmentService>(s => s.DeleteAsync(apartment.Id)));
        ConsoleOutput.Info("b) Talebi olan sakin silinmeye çalışılıyor:");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IResidentService>(s => s.DeleteAsync(resident.Id)));
        ConsoleOutput.Info("c) Sakini olan daire 'Boş' durumuna getirilmeye çalışılıyor:");
        await ExpectDomainErrorAsync(() => _runner.RunAsync<IApartmentService, ApartmentDto>(
            s => s.ChangeStatusAsync(apartment.Id, ApartmentStatus.Vacant)));
    }

    /// <summary>
    /// Gösterim dairesini bulur ve sırasıyla talepleri, sakinleri ve daireyi siler
    /// (silme kuralları gereği bu sıra zorunludur).
    /// </summary>
    private async Task CleanupAsync(bool silentIfNothing)
    {
        var apartments = await _runner.RunAsync<IApartmentService, IReadOnlyList<ApartmentDto>>(
            s => s.SearchAsync(DemoApartmentNumber));
        var demoApartment = apartments.FirstOrDefault(a => a.ApartmentNumber == DemoApartmentNumber);
        if (demoApartment is null)
        {
            if (!silentIfNothing)
            {
                ConsoleOutput.Info("Silinecek gösterim kaydı yok.");
            }

            return;
        }

        var requests = await _runner.RunAsync<IMaintenanceRequestService, IReadOnlyList<MaintenanceRequestDto>>(
            s => s.GetAllAsync());
        var residents = await _runner.RunAsync<IResidentService, IReadOnlyList<ResidentDto>>(
            s => s.GetByApartmentAsync(demoApartment.Id));
        var residentIds = residents.Select(r => r.Id).ToHashSet();

        var demoRequests = requests
            .Where(r => r.ApartmentId == demoApartment.Id || residentIds.Contains(r.ResidentId))
            .ToList();
        foreach (var request in demoRequests)
        {
            await _runner.RunAsync<IMaintenanceRequestService>(s => s.DeleteAsync(request.Id));
        }

        foreach (var resident in residents)
        {
            await _runner.RunAsync<IResidentService>(s => s.DeleteAsync(resident.Id));
        }

        await _runner.RunAsync<IApartmentService>(s => s.DeleteAsync(demoApartment.Id));
        ConsoleOutput.Info($"{(silentIfNothing ? "Önceki çalıştırmadan kalan " : "")}{demoRequests.Count} talep, "
            + $"{residents.Count} sakin ve 1 daire ({DemoApartmentNumber}) silindi.");
    }

    /// <summary>İşlemin bir DomainException ile reddedilmesi beklenir; Türkçe mesaj gösterilir.</summary>
    private static async Task ExpectDomainErrorAsync(Func<Task> action)
    {
        try
        {
            await action();
            ConsoleOutput.Warning("Beklenen hata oluşmadı!");
        }
        catch (DomainException ex)
        {
            ConsoleOutput.Warning($"Reddedildi [{ex.GetType().Name}]: {ex.Message}");
        }
    }

    private static void PrintAllowed(MaintenanceRequestDto request)
    {
        var allowed = request.AllowedNextStatuses.Count == 0
            ? "(yok — talep kapandı)"
            : string.Join(", ", request.AllowedNextStatuses.Select(s => s.ToDisplayName()));
        ConsoleOutput.Info($"İzin verilen sonraki durumlar: {allowed}");
    }

    private void Step(string text) => ConsoleOutput.Section($"Adım {++_step}: {text}");
}
