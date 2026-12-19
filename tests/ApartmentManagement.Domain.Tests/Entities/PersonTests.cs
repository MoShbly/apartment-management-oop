using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Exceptions;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Domain.Tests.Entities;

public class PersonTests
{
    [Fact]
    public void Resident_Constructor_SetsTrimmedValues()
    {
        var resident = new Resident("  Ayşe ", " Yılmaz ", TestData.Phone(), 7, "  ayse@example.com ");

        Assert.Equal("Ayşe", resident.FirstName);
        Assert.Equal("Yılmaz", resident.LastName);
        Assert.Equal("Ayşe Yılmaz", resident.FullName);
        Assert.Equal("ayse@example.com", resident.Email);
        Assert.Equal(7, resident.ApartmentId);
    }

    [Fact]
    public void Resident_WithoutEmail_HasNullEmail()
    {
        var resident = new Resident("Ali", "Demir", TestData.Phone(), 1, "   ");

        Assert.Null(resident.Email);
    }

    [Theory]
    [InlineData("", "Yılmaz", "Ad boş olamaz.")]
    [InlineData("Ayşe", " ", "Soyad boş olamaz.")]
    [InlineData("A", "Yılmaz", "Ad 2 ile 50 karakter arasında olmalıdır.")]
    public void Resident_WithInvalidName_ThrowsWithTurkishMessage(string first, string last, string expectedMessage)
    {
        var ex = Assert.Throws<DomainValidationException>(() => new Resident(first, last, TestData.Phone(), 1));

        Assert.Equal(expectedMessage, ex.Message);
    }

    [Theory]
    [InlineData("ayse")]
    [InlineData("ayse@")]
    [InlineData("ayse@example")]
    [InlineData("ay se@example.com")]
    public void Resident_WithInvalidEmail_Throws(string email)
    {
        var ex = Assert.Throws<DomainValidationException>(() => new Resident("Ayşe", "Yılmaz", TestData.Phone(), 1, email));

        Assert.Equal(nameof(Person.Email), ex.FieldName);
    }

    [Fact]
    public void Resident_WithNullPhone_Throws()
    {
        Assert.Throws<DomainValidationException>(() => new Resident("Ayşe", "Yılmaz", null!, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Resident_WithInvalidApartmentId_Throws(int apartmentId)
    {
        var ex = Assert.Throws<DomainValidationException>(() => new Resident("Ayşe", "Yılmaz", TestData.Phone(), apartmentId));

        Assert.Equal(nameof(Resident.ApartmentId), ex.FieldName);
    }

    [Fact]
    public void AssignToApartment_ChangesApartmentId()
    {
        var resident = TestData.Resident();

        resident.AssignToApartment(5);

        Assert.Equal(5, resident.ApartmentId);
    }

    [Fact]
    public void Rename_ChangesNames()
    {
        var resident = TestData.Resident();

        resident.Rename("Fatma", "Çelik");

        Assert.Equal("Fatma Çelik", resident.FullName);
    }

    [Fact]
    public void Rename_WithInvalidLastName_DoesNotPartiallyUpdate()
    {
        var resident = TestData.Resident();

        Assert.Throws<DomainValidationException>(() => resident.Rename("Fatma", ""));
        Assert.Equal("Ayşe Yılmaz", resident.FullName);
    }

    [Fact]
    public void UpdateContactInfo_ChangesPhoneAndEmail()
    {
        var resident = TestData.Resident();
        var newPhone = PhoneNumber.Create("0532 999 88 77");

        resident.UpdateContactInfo(newPhone, null);

        Assert.Equal(newPhone, resident.PhoneNumber);
        Assert.Null(resident.Email);
    }

    [Fact]
    public void UpdateContactInfo_WithInvalidEmail_DoesNotChangePhone()
    {
        var resident = TestData.Resident();
        var originalPhone = resident.PhoneNumber;

        Assert.Throws<DomainValidationException>(
            () => resident.UpdateContactInfo(PhoneNumber.Create("0532 999 88 77"), "gecersiz"));
        Assert.Equal(originalPhone, resident.PhoneNumber);
        Assert.Equal("ayse@example.com", resident.Email);
    }

    [Fact]
    public void BuildingManager_Constructor_SetsTitleAndCompany()
    {
        var manager = new BuildingManager("Mehmet", "Kaya", TestData.Phone(), " Site Yöneticisi ", companyName: "Örnek Yönetim Ltd.");

        Assert.Equal("Site Yöneticisi", manager.Title);
        Assert.Equal("Örnek Yönetim Ltd.", manager.CompanyName);
    }

    [Fact]
    public void BuildingManager_WithEmptyTitle_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(() => new BuildingManager("Mehmet", "Kaya", TestData.Phone(), ""));

        Assert.Equal("Unvan boş olamaz.", ex.Message);
    }
}
