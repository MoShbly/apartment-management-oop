using ApartmentManagement.Domain.ValueObjects;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApartmentManagement.Infrastructure.Persistence.Converters;

/// <summary>
/// Değer nesnesi <see cref="PhoneNumber"/> ↔ metin dönüşümü.
/// Veritabanında normalleştirilmiş 11 haneli değer (örn. "05550001122") saklanır.
/// </summary>
public sealed class PhoneNumberConverter : ValueConverter<PhoneNumber, string>
{
    public PhoneNumberConverter()
        : base(
            phone => phone.Value,
            value => PhoneNumber.Create(value))
    {
    }
}