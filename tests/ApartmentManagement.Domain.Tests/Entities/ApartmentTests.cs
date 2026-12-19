using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.Tests.Entities;

public class ApartmentTests
{
    [Fact]
    public void Constructor_WithValidData_SetsPropertiesAndDefaults()
    {
        var before = DateTime.UtcNow;

        var apartment = new Apartment("12", 3);

        Assert.Equal("12", apartment.ApartmentNumber);
        Assert.Equal(3, apartment.Floor);
        Assert.Equal(ApartmentStatus.Vacant, apartment.Status);
        Assert.Empty(apartment.Residents);
        Assert.InRange(apartment.CreatedAt, before, DateTime.UtcNow);
        Assert.Equal(DateTimeKind.Utc, apartment.CreatedAt.Kind);
    }

    [Theory]
    [InlineData(" a-3 ", "A-3")]
    [InlineData("b12", "B12")]
    [InlineData("10/c", "10/C")]
    public void Constructor_NormalizesApartmentNumber(string input, string expected)
    {
        var apartment = new Apartment(input, 1);

        Assert.Equal(expected, apartment.ApartmentNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyNumber_ThrowsWithTurkishMessage(string? number)
    {
        var ex = Assert.Throws<DomainValidationException>(() => new Apartment(number!, 1));

        Assert.Equal("Daire numarası boş olamaz.", ex.Message);
        Assert.Equal(nameof(Apartment.ApartmentNumber), ex.FieldName);
    }

    [Theory]
    [InlineData("12345678901")]
    [InlineData("A 1")]
    [InlineData("A#1")]
    public void Constructor_WithInvalidNumber_Throws(string number)
    {
        Assert.Throws<DomainValidationException>(() => new Apartment(number, 1));
    }

    [Theory]
    [InlineData(-6)]
    [InlineData(201)]
    public void Constructor_WithFloorOutOfRange_Throws(int floor)
    {
        var ex = Assert.Throws<DomainValidationException>(() => new Apartment("1", floor));

        Assert.Equal(nameof(Apartment.Floor), ex.FieldName);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(0)]
    [InlineData(200)]
    public void Constructor_WithFloorOnBoundary_Succeeds(int floor)
    {
        Assert.Equal(floor, new Apartment("1", floor).Floor);
    }

    [Fact]
    public void UpdateDetails_ChangesNumberAndFloor()
    {
        var apartment = new Apartment("1", 1);

        apartment.UpdateDetails("2b", 5);

        Assert.Equal("2B", apartment.ApartmentNumber);
        Assert.Equal(5, apartment.Floor);
    }

    [Fact]
    public void UpdateDetails_WithInvalidFloor_ThrowsAndKeepsOldValues()
    {
        var apartment = new Apartment("1", 1);

        Assert.Throws<DomainValidationException>(() => apartment.UpdateDetails("9", 500));
        Assert.Equal("1", apartment.ApartmentNumber);
        Assert.Equal(1, apartment.Floor);
    }

    [Fact]
    public void ChangeStatus_WithDefinedValue_ChangesStatus()
    {
        var apartment = new Apartment("1", 1);

        apartment.ChangeStatus(ApartmentStatus.UnderMaintenance);

        Assert.Equal(ApartmentStatus.UnderMaintenance, apartment.Status);
    }

    [Fact]
    public void ChangeStatus_WithUndefinedValue_Throws()
    {
        var apartment = new Apartment("1", 1);

        Assert.Throws<DomainValidationException>(() => apartment.ChangeStatus((ApartmentStatus)99));
    }

    [Fact]
    public void Residents_IsReadOnlyCollection()
    {
        var apartment = new Apartment("1", 1);

        Assert.IsAssignableFrom<IReadOnlyCollection<Resident>>(apartment.Residents);
        Assert.False(apartment.Residents is List<Resident>);
    }

    [Fact]
    public void ToString_ReturnsTurkishDescription()
    {
        Assert.Equal("Daire A-3 (Kat 2)", new Apartment("a-3", 2).ToString());
    }
}
