using ApartmentManagement.Domain.Common;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.Entities;

/// <summary>
/// Daire varlığı. Kapsülleme: tüm özellikler private set; değişiklikler yalnızca
/// <see cref="UpdateDetails"/> ve <see cref="ChangeStatus"/> üzerinden, doğrulanarak yapılır.
/// </summary>
public class Apartment : BaseEntity
{
    public const int MinFloor = -5;
    public const int MaxFloor = 200;
    public const int MaxNumberLength = 10;

    /// <summary>Koleksiyon: sakinler private List içinde tutulur, dışarıya salt-okunur verilir.</summary>
    private readonly List<Resident> _residents = new();

    /// <summary>EF Core için parametresiz yapıcı.</summary>
    private Apartment()
    {
        ApartmentNumber = string.Empty;
    }

    public Apartment(string apartmentNumber, int floor, ApartmentStatus status = ApartmentStatus.Vacant)
    {
        ApartmentNumber = string.Empty;
        UpdateDetails(apartmentNumber, floor);
        ChangeStatus(status);
    }

    /// <summary>Daire numarası; kırpılmış ve büyük harfe çevrilmiş (örn. " a-3 " → "A-3").</summary>
    public string ApartmentNumber { get; private set; }

    public int Floor { get; private set; }

    public ApartmentStatus Status { get; private set; }

    /// <summary>Dışarıdan Add/Remove yapılamaz (IReadOnlyCollection).</summary>
    public IReadOnlyCollection<Resident> Residents => _residents.AsReadOnly();

    public void UpdateDetails(string apartmentNumber, int floor)
    {
        // Önce doğrula, sonra ata: hata olursa nesne yarım güncellenmez.
        var validNumber = NormalizeNumber(apartmentNumber);
        var validFloor = Guard.InRange(floor, MinFloor, MaxFloor, nameof(Floor), "Kat");
        ApartmentNumber = validNumber;
        Floor = validFloor;
    }

    public void ChangeStatus(ApartmentStatus status)
    {
        Status = Guard.DefinedEnum(status, nameof(Status), "daire durumu");
    }

    public override string ToString() => $"Daire {ApartmentNumber} (Kat {Floor})";

    /// <summary>Harf, rakam, '-' ve '/' içeren 1-10 karakterlik numara; büyük harfe çevrilir.</summary>
    private static string NormalizeNumber(string apartmentNumber)
    {
        var number = Guard.RequiredText(apartmentNumber, nameof(ApartmentNumber), "Daire numarası", 1, MaxNumberLength)
            .ToUpperInvariant();

        if (!number.All(c => char.IsLetterOrDigit(c) || c is '-' or '/'))
        {
            throw new DomainValidationException(
                nameof(ApartmentNumber),
                "Daire numarası yalnızca harf, rakam, '-' ve '/' içerebilir.");
        }

        return number;
    }
}
