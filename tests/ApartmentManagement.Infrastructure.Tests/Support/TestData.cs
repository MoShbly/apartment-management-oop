using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.ValueObjects;
using ApartmentManagement.Infrastructure.Persistence.Context;

namespace ApartmentManagement.Infrastructure.Tests.Support;

/// <summary>Testlerde kullanılan küçük örnek veri oluşturucuları (uydurma veriler).</summary>
internal static class TestData
{
    public static async Task<Apartment> AddApartmentAsync(
        AppDbContext context,
        string number = "A-1",
        int floor = 1,
        ApartmentStatus status = ApartmentStatus.Vacant)
    {
        var apartment = new Apartment(number, floor, status);
        context.Apartments.Add(apartment);
        await context.SaveChangesAsync();
        return apartment;
    }

    public static async Task<Resident> AddResidentAsync(
        AppDbContext context,
        int apartmentId,
        string firstName = "Ahmet",
        string lastName = "Yılmaz",
        string phone = "0555 000 00 01",
        string? email = null)
    {
        var resident = new Resident(firstName, lastName, PhoneNumber.Create(phone), apartmentId, email);
        context.Residents.Add(resident);
        await context.SaveChangesAsync();
        return resident;
    }

    public static async Task<MaintenanceRequest> AddRequestAsync(
        AppDbContext context,
        Resident resident,
        string title = "Asansör arızası",
        string description = "15. katta asansör çalışmıyor ve kapısı açılmıyor.",
        RequestCategory category = RequestCategory.Elevator,
        RequestPriority priority = RequestPriority.High,
        DateTime? createdAt = null,
        RequestCategory? aiCategory = null,
        float? aiConfidence = null)
    {
        var request = new MaintenanceRequest(
            title, description, category, priority, resident.Id, resident.ApartmentId, aiCategory, aiConfidence);
        context.MaintenanceRequests.Add(request);
        if (createdAt.HasValue)
        {
            context.Entry(request).Property(r => r.CreatedAt).CurrentValue = createdAt.Value;
        }

        await context.SaveChangesAsync();
        return request;
    }
}