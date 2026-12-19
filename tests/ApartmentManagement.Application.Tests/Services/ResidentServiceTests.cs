using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Tests.Fakes;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Tests.Services;

public class ResidentServiceTests
{
    private readonly TestEnvironment _env = new();

    private static CreateResidentDto NewResident(int apartmentId, string phone = "0532 123 45 67") =>
        new("Zeynep", "Arslan", phone, "zeynep@example.com", apartmentId);

    [Fact]
    public async Task CreateAsync_ValidDto_ReturnsDtoWithFormattedPhoneAndApartmentNumber()
    {
        var apartment = _env.AddApartment("C-4");

        var dto = await _env.ResidentService.CreateAsync(NewResident(apartment.Id, "+90 532 123 45 67"));

        Assert.True(dto.Id > 0);
        Assert.Equal("Zeynep Arslan", dto.FullName);
        Assert.Equal("0532 123 45 67", dto.PhoneNumber);
        Assert.Equal("C-4", dto.ApartmentNumber);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task CreateAsync_InVacantApartment_SetsApartmentOccupied()
    {
        var apartment = _env.AddApartment();

        await _env.ResidentService.CreateAsync(NewResident(apartment.Id));

        Assert.Equal(ApartmentStatus.Occupied, apartment.Status);
    }

    [Fact]
    public async Task CreateAsync_InUnderMaintenanceApartment_KeepsStatus()
    {
        var apartment = _env.AddApartment(status: ApartmentStatus.UnderMaintenance);

        await _env.ResidentService.CreateAsync(NewResident(apartment.Id));

        Assert.Equal(ApartmentStatus.UnderMaintenance, apartment.Status);
    }

    [Fact]
    public async Task CreateAsync_MissingApartment_ThrowsEntityNotFound()
    {
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => _env.ResidentService.CreateAsync(NewResident(99)));
        Assert.Equal("Daire", ex.EntityName);
        Assert.Empty(_env.Db.Residents);
    }

    [Fact]
    public async Task CreateAsync_NoApartmentSelected_ThrowsValidation()
    {
        var ex = await Assert.ThrowsAsync<DomainValidationException>(() => _env.ResidentService.CreateAsync(NewResident(0)));
        Assert.Equal("Lütfen sakin için bir daire seçiniz.", ex.Message);
    }

    [Theory]
    [InlineData("", "Telefon numarası boş olamaz.")]
    [InlineData("12345", "Geçerli bir telefon numarası giriniz (örn. 0532 123 45 67).")]
    public async Task CreateAsync_BadPhone_ThrowsValidation(string phone, string expectedMessage)
    {
        var apartment = _env.AddApartment();

        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.ResidentService.CreateAsync(NewResident(apartment.Id, phone)));

        Assert.Equal(expectedMessage, ex.Message);
    }

    [Fact]
    public async Task UpdateAsync_MoveLastResident_OldVacantNewOccupied()
    {
        var oldApartment = _env.AddApartment("A-1", status: ApartmentStatus.Occupied);
        var newApartment = _env.AddApartment("A-2");
        var resident = _env.AddResident(oldApartment);

        var dto = await _env.ResidentService.UpdateAsync(
            resident.Id, new UpdateResidentDto("Ayşe", "Yılmaz", "0555 222 33 44", null, newApartment.Id));

        Assert.Equal(newApartment.Id, dto.ApartmentId);
        Assert.Equal("A-2", dto.ApartmentNumber);
        Assert.Equal(ApartmentStatus.Vacant, oldApartment.Status);
        Assert.Equal(ApartmentStatus.Occupied, newApartment.Status);
    }

    [Fact]
    public async Task UpdateAsync_MoveOneOfTwoResidents_OldStaysOccupied()
    {
        var oldApartment = _env.AddApartment("A-1", status: ApartmentStatus.Occupied);
        var newApartment = _env.AddApartment("A-2");
        var resident = _env.AddResident(oldApartment);
        _env.AddResident(oldApartment, "Can", "Demir");

        await _env.ResidentService.UpdateAsync(
            resident.Id, new UpdateResidentDto("Ayşe", "Yılmaz", "0555 222 33 44", null, newApartment.Id));

        Assert.Equal(ApartmentStatus.Occupied, oldApartment.Status);
    }

    [Fact]
    public async Task UpdateAsync_ChangesNameAndContact()
    {
        var apartment = _env.AddApartment(status: ApartmentStatus.Occupied);
        var resident = _env.AddResident(apartment);

        var dto = await _env.ResidentService.UpdateAsync(
            resident.Id, new UpdateResidentDto("Elif", "Şahin", "5551234567", "elif@example.com", apartment.Id));

        Assert.Equal("Elif Şahin", dto.FullName);
        Assert.Equal("0555 123 45 67", dto.PhoneNumber);
        Assert.Equal("elif@example.com", resident.Email);
    }

    [Fact]
    public async Task UpdateAsync_Missing_ThrowsEntityNotFound()
    {
        var apartment = _env.AddApartment();

        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => _env.ResidentService.UpdateAsync(55, new UpdateResidentDto("Elif", "Şahin", "5551234567", null, apartment.Id)));

        Assert.Equal("Sakin bulunamadı (Id: 55).", ex.Message);
    }

    [Fact]
    public async Task DeleteAsync_WithRequests_ThrowsBusinessRule()
    {
        var apartment = _env.AddApartment();
        var resident = _env.AddResident(apartment);
        _env.AddRequest(resident);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() => _env.ResidentService.DeleteAsync(resident.Id));

        Assert.StartsWith("Bu sakine ait talepler olduğu için silinemez", ex.Message);
        Assert.Single(_env.Db.Residents);
    }

    [Fact]
    public async Task DeleteAsync_LastResident_RemovesAndSetsApartmentVacant()
    {
        var apartment = _env.AddApartment(status: ApartmentStatus.Occupied);
        var resident = _env.AddResident(apartment);

        await _env.ResidentService.DeleteAsync(resident.Id);

        Assert.Empty(_env.Db.Residents);
        Assert.Equal(ApartmentStatus.Vacant, apartment.Status);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task DeleteAsync_LastResidentOfUnderMaintenance_KeepsStatus()
    {
        var apartment = _env.AddApartment(status: ApartmentStatus.UnderMaintenance);
        var resident = _env.AddResident(apartment);

        await _env.ResidentService.DeleteAsync(resident.Id);

        Assert.Equal(ApartmentStatus.UnderMaintenance, apartment.Status);
    }

    [Fact]
    public async Task GetAllAndSearch_ReturnSortedDtosWithApartmentNumber()
    {
        var apartment = _env.AddApartment("D-2");
        _env.AddResident(apartment, "Can", "Yıldız");
        _env.AddResident(apartment, "Ali", "Aydın", "ali@example.com");

        var all = await _env.ResidentService.GetAllAsync();
        var found = await _env.ResidentService.SearchAsync("ali@");

        Assert.Equal(["Aydın", "Yıldız"], all.Select(r => r.LastName));
        Assert.All(all, r => Assert.Equal("D-2", r.ApartmentNumber));
        Assert.Equal("Ali Aydın", Assert.Single(found).FullName);
    }

    [Fact]
    public async Task GetByApartmentAsync_ReturnsOnlyThatApartment()
    {
        var a1 = _env.AddApartment("A-1");
        var a2 = _env.AddApartment("A-2");
        _env.AddResident(a1);
        _env.AddResident(a2, "Can", "Demir");

        var result = await _env.ResidentService.GetByApartmentAsync(a2.Id);

        Assert.Equal("Can Demir", Assert.Single(result).FullName);
    }
}
