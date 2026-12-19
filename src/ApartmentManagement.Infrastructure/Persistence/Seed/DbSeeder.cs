using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.ValueObjects;
using ApartmentManagement.Infrastructure.Persistence.Context;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Persistence.Seed;

/// <summary>
/// Sunum ve deneme için örnek veri ekler. TÜM VERİLER UYDURMADIR: isimler hayalidir,
/// telefonlar "0555 000 xx xx" biçimindedir, e-postalar example.com alan adını kullanır.
/// Idempotent: veritabanında en az bir daire varsa hiçbir şey eklenmez.
/// </summary>
public static class DbSeeder
{
    /// <summary>Örnek verileri ekler. Veri eklendiyse true, zaten veri varsa false döner.</summary>
    public static async Task<bool> SeedAsync(AppDbContext context, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        // Herhangi bir tabloda kayıt varsa örnek veri eklenmez: kullanıcı tüm daireleri silse bile
        // (ör. yönetici kaydı kaldığı için) örnek veriler yeniden eklenmez.
        if (await context.Apartments.AnyAsync(ct)
            || await context.People.AnyAsync(ct)
            || await context.MaintenanceRequests.AnyAsync(ct))
        {
            return false;
        }

        // Tek işlem (transaction): yarıda kalan bir ekleme veritabanını tutarsız bırakmaz.
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        var apartments = CreateApartments();
        context.Apartments.AddRange(apartments.Values);
        await context.SaveChangesAsync(ct);

        var residents = CreateResidents(apartments);
        context.Residents.AddRange(residents.Values);
        context.BuildingManagers.Add(new BuildingManager(
            "Murat",
            "Öztürk",
            PhoneNumber.Create("0555 000 00 99"),
            "Site Yöneticisi",
            "yonetim@example.com",
            "Örnek Yönetim Hizmetleri"));
        await context.SaveChangesAsync(ct);

        AddRequests(context, residents);
        await context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
        return true;
    }

    /// <summary>8 daire, 5 kat. Sakini olanlar Occupied; A-4 ve B-2 boş; B-3 bakımda.</summary>
    private static Dictionary<string, Apartment> CreateApartments()
    {
        var list = new[]
        {
            new Apartment("A-1", 1, ApartmentStatus.Occupied),
            new Apartment("A-2", 1, ApartmentStatus.Occupied),
            new Apartment("A-3", 2, ApartmentStatus.Occupied),
            new Apartment("A-4", 2, ApartmentStatus.Vacant),
            new Apartment("B-1", 3, ApartmentStatus.Occupied),
            new Apartment("B-2", 3, ApartmentStatus.Vacant),
            new Apartment("B-3", 4, ApartmentStatus.UnderMaintenance),
            new Apartment("C-15", 15, ApartmentStatus.Occupied)
        };

        return list.ToDictionary(a => a.ApartmentNumber);
    }

    /// <summary>10 hayali sakin; anahtar kısa bir takma addır (talepleri eşlemek için).</summary>
    private static Dictionary<string, Resident> CreateResidents(Dictionary<string, Apartment> apartments)
    {
        Resident Create(string first, string last, string phone, string apartmentNumber, string? email = null) =>
            new(first, last, PhoneNumber.Create(phone), apartments[apartmentNumber].Id, email);

        return new Dictionary<string, Resident>
        {
            ["ahmet"] = Create("Ahmet", "Yılmaz", "0555 000 00 01", "A-1", "ahmet.yilmaz@example.com"),
            ["ayse"] = Create("Ayşe", "Yılmaz", "0555 000 00 02", "A-1"),
            ["mehmet"] = Create("Mehmet", "Kaya", "0555 000 00 03", "A-2", "mehmet.kaya@example.com"),
            ["fatma"] = Create("Fatma", "Kaya", "0555 000 00 04", "A-2"),
            ["ali"] = Create("Ali", "Demir", "0555 000 00 05", "A-3", "ali.demir@example.com"),
            ["zeynep"] = Create("Zeynep", "Demir", "0555 000 00 06", "A-3"),
            ["mustafa"] = Create("Mustafa", "Çelik", "0555 000 00 07", "B-1", "mustafa.celik@example.com"),
            ["elif"] = Create("Elif", "Çelik", "0555 000 00 08", "B-1"),
            ["huseyin"] = Create("Hüseyin", "Şahin", "0555 000 00 09", "C-15", "huseyin.sahin@example.com"),
            ["emine"] = Create("Emine", "Şahin", "0555 000 00 10", "C-15")
        };
    }

    /// <summary>
    /// 12 talep: tüm kategoriler, öncelikler ve durumlar temsil edilir. İşlemde/Tamamlandı/İptal durumlarına
    /// yalnızca domain'in izin verdiği geçişlerle (ChangeStatus) ulaşılır.
    /// </summary>
    private static void AddRequests(AppDbContext context, Dictionary<string, Resident> residents)
    {
        var now = DateTime.UtcNow;

        void Add(
            int daysAgo,
            string residentKey,
            string title,
            string description,
            RequestCategory category,
            RequestPriority priority,
            RequestStatus[] statusPath,
            RequestCategory? aiCategory = null,
            float? aiConfidence = null)
        {
            var resident = residents[residentKey];
            var request = new MaintenanceRequest(
                title, description, category, priority, resident.Id, resident.ApartmentId, aiCategory, aiConfidence);

            foreach (var status in statusPath)
            {
                request.ChangeStatus(status);
            }

            context.MaintenanceRequests.Add(request);

            // CreatedAt korumalı (protected set) olduğu için örnek tarihi EF Core üzerinden atanır.
            context.Entry(request).Property(r => r.CreatedAt).CurrentValue = now.AddDays(-daysAgo);
        }

        RequestStatus[] pending = [];
        RequestStatus[] inProgress = [RequestStatus.InProgress];
        RequestStatus[] completed = [RequestStatus.InProgress, RequestStatus.Completed];
        RequestStatus[] cancelled = [RequestStatus.Cancelled];
        RequestStatus[] cancelledAfterWork = [RequestStatus.InProgress, RequestStatus.Cancelled];

        Add(1, "huseyin", "Asansör çalışmıyor",
            "15. katta asansör çalışmıyor ve kapısı açılmıyor.",
            RequestCategory.Elevator, RequestPriority.High, pending, RequestCategory.Elevator, 0.92f);
        Add(2, "mehmet", "Salonda elektrik yok",
            "Salondaki prizlerde elektrik yok, sigorta sürekli atıyor.",
            RequestCategory.Electrical, RequestPriority.High, inProgress);
        Add(20, "ali", "Banyo musluğu damlatıyor",
            "Banyodaki musluk sürekli damlatıyor, su faturası arttı.",
            RequestCategory.Plumbing, RequestPriority.Medium, completed);
        Add(3, "ayse", "Merdivenler kirli",
            "Bina merdivenleri bir haftadır temizlenmedi, çöp kokusu var.",
            RequestCategory.Cleaning, RequestPriority.Low, pending, RequestCategory.Cleaning, 0.81f);

        // AI önerisi kullanıcı tarafından değiştirildi (Other → Security): IsAiSuggestionOverridden = true.
        Add(4, "mustafa", "Giriş kapısı kilitlenmiyor",
            "Ana giriş kapısının kilidi bozuk, kapı gece açık kalıyor.",
            RequestCategory.Security, RequestPriority.High, inProgress, RequestCategory.Other, 0.42f);
        Add(5, "zeynep", "Otopark lambaları yanmıyor",
            "Otoparktaki lambalar yanmıyor, akşamları çok karanlık oluyor.",
            RequestCategory.Electrical, RequestPriority.Medium, pending, RequestCategory.Electrical, 0.77f);
        Add(0, "fatma", "Mutfak lavabosu tıkalı",
            "Mutfak lavabosu tıkandı, su hiç gitmiyor.",
            RequestCategory.Plumbing, RequestPriority.High, pending);
        Add(30, "emine", "Asansör ses yapıyor",
            "Asansör hareket ederken yüksek sesle gıcırdıyor.",
            RequestCategory.Elevator, RequestPriority.Medium, completed);
        Add(12, "elif", "Çöp konteyneri taştı",
            "Bahçedeki çöp konteyneri taşmış, günlerdir boşaltılmıyor.",
            RequestCategory.Cleaning, RequestPriority.Medium, cancelled);
        Add(6, "ahmet", "Güvenlik kamerası arızalı",
            "Giriş kapısındaki güvenlik kamerası görüntü vermiyor.",
            RequestCategory.Security, RequestPriority.Medium, pending);
        Add(25, "ahmet", "Bahçe kapısı gıcırdıyor",
            "Bahçe kapısının menteşeleri gıcırdıyor, yağlanması gerekiyor.",
            RequestCategory.Other, RequestPriority.Low, completed);
        Add(15, "mehmet", "Giriş duvarı boyası",
            "Apartman girişindeki duvar boyası dökülüyor, yeniden boyanmalı.",
            RequestCategory.Other, RequestPriority.Low, cancelledAfterWork);
    }
}