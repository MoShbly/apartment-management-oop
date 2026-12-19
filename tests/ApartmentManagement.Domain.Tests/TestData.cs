using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Domain.Tests;

/// <summary>Testlerde tekrar kullanılan geçerli örnek nesneler (sahte veriler).</summary>
internal static class TestData
{
    public static PhoneNumber Phone() => PhoneNumber.Create("0555 111 22 33");

    public static Resident Resident() => new("Ayşe", "Yılmaz", Phone(), apartmentId: 1, email: "ayse@example.com");

    public static BuildingManager Manager() => new("Mehmet", "Kaya", Phone(), "Site Yöneticisi");

    public static MaintenanceRequest Request(RequestCategory? aiCategory = null, float? aiConfidence = null) =>
        new(
            "Asansör çalışmıyor",
            "B blok asansörü 3. katta durdu.",
            RequestCategory.Elevator,
            RequestPriority.High,
            residentId: 1,
            apartmentId: 1,
            aiCategory,
            aiConfidence);

    /// <summary>Talebi verilen duruma izin verilen yoldan getirir.</summary>
    public static MaintenanceRequest RequestIn(RequestStatus status)
    {
        var request = Request();
        switch (status)
        {
            case RequestStatus.InProgress:
                request.ChangeStatus(RequestStatus.InProgress);
                break;
            case RequestStatus.Completed:
                request.ChangeStatus(RequestStatus.InProgress);
                request.ChangeStatus(RequestStatus.Completed);
                break;
            case RequestStatus.Cancelled:
                request.ChangeStatus(RequestStatus.Cancelled);
                break;
        }

        return request;
    }
}
