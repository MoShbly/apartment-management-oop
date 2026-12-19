using ApartmentManagement.Application.Tests.Fakes;

namespace ApartmentManagement.Application.Tests.Services;

public class ContactDirectoryServiceTests
{
    private readonly TestEnvironment _env = new();

    [Fact]
    public async Task GetAllContactsAsync_MixesManagersAndResidents_WithPolymorphicRoles()
    {
        var apartment = _env.AddApartment("C-3");
        _env.AddResident(apartment, "Zeynep", "Arslan");
        _env.AddManager("Mehmet", "Kaya");

        var contacts = await _env.ContactService.GetAllContactsAsync();

        Assert.Equal(2, contacts.Count);
        Assert.Equal("Mehmet Kaya", contacts[0].FullName);
        Assert.Equal("Bina Yöneticisi", contacts[0].Role);
        Assert.Null(contacts[0].ApartmentNumber);
        Assert.Equal("Daire Sakini", contacts[1].Role);
        Assert.Equal("C-3", contacts[1].ApartmentNumber);
    }

    [Fact]
    public async Task GetAllContactsAsync_PhoneIsDisplayFormatted()
    {
        _env.AddManager();

        var contact = Assert.Single(await _env.ContactService.GetAllContactsAsync());

        Assert.Equal("0555 999 88 77", contact.Phone);
    }

    [Theory]
    [InlineData("kaya", "Mehmet Kaya")]
    [InlineData("05559998877", "Mehmet Kaya")]
    [InlineData("c-3", "Zeynep Arslan")]
    public async Task SearchAsync_MatchesNamePhoneOrApartment(string term, string expectedName)
    {
        _env.AddResident(_env.AddApartment("C-3"), "Zeynep", "Arslan");
        _env.AddManager("Mehmet", "Kaya");

        var result = await _env.ContactService.SearchAsync(term);

        Assert.Equal(expectedName, Assert.Single(result).FullName);
    }

    [Theory]
    [InlineData("sahin")]
    [InlineData("ŞAHİN")]
    [InlineData("şahin")]
    public async Task SearchAsync_IsTurkishCharacterInsensitive_LikeResidentSearch(string term)
    {
        // Regresyon (QA L3): rehber araması da sakin araması gibi Türkçe karakter duyarsız olmalı.
        _env.AddResident(_env.AddApartment("D-4"), "Ali", "Şahin");

        var result = await _env.ContactService.SearchAsync(term);

        Assert.Equal("Ali Şahin", Assert.Single(result).FullName);
    }
}
