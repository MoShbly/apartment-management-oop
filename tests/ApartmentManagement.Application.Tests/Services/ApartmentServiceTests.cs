using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Tests.Fakes;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Tests.Services;

public class ApartmentServiceTests
{
    private readonly TestEnvironment _env = new();

    [Fact]
    public async Task CreateAsync_ValidDto_SavesAndReturnsNormalizedDto()
    {
        var dto = await _env.ApartmentService.CreateAsync(new CreateApartmentDto(" a-3 ", 2));

        Assert.True(dto.Id > 0);
        Assert.Equal("A-3", dto.ApartmentNumber);
        Assert.Equal(2, dto.Floor);
        Assert.Equal(ApartmentStatus.Vacant, dto.Status);
        Assert.Equal("Boş", dto.StatusDisplay);
        Assert.Equal(0, dto.ResidentCount);
        Assert.Single(_env.Db.Apartments);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task CreateAsync_DuplicateNumberDifferentCase_ThrowsDuplicateEntity()
    {
        _env.AddApartment("B-1");

        var ex = await Assert.ThrowsAsync<DuplicateEntityException>(
            () => _env.ApartmentService.CreateAsync(new CreateApartmentDto(" b-1", 3)));

        Assert.Equal("Daire zaten kayıtlı: B-1.", ex.Message);
        Assert.Equal(0, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task CreateAsync_EmptyNumber_ThrowsValidationWithTurkishMessage()
    {
        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.ApartmentService.CreateAsync(new CreateApartmentDto("  ", 1)));

        Assert.Equal("ApartmentNumber", ex.FieldName);
        Assert.Equal("Daire numarası boş olamaz.", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_InvalidFloor_DomainValidationBubblesUp()
    {
        await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.ApartmentService.CreateAsync(new CreateApartmentDto("C-1", 500)));
        Assert.Empty(_env.Db.Apartments);
    }

    [Fact]
    public async Task CreateAsync_OccupiedWithoutResidents_ThrowsBusinessRule()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _env.ApartmentService.CreateAsync(new CreateApartmentDto("C-2", 1, ApartmentStatus.Occupied)));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsResidentCountsAndSortsByFloor()
    {
        var upper = _env.AddApartment("B-5", floor: 5);
        var lower = _env.AddApartment("A-1", floor: 1);
        _env.AddResident(upper);
        _env.AddResident(upper, "Can", "Demir");

        var result = await _env.ApartmentService.GetAllAsync();

        Assert.Equal([lower.Id, upper.Id], result.Select(a => a.Id));
        Assert.Equal(0, result[0].ResidentCount);
        Assert.Equal(2, result[1].ResidentCount);
    }

    [Fact]
    public async Task GetByIdAsync_Missing_ThrowsEntityNotFound()
    {
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => _env.ApartmentService.GetByIdAsync(42));
        Assert.Equal("Daire bulunamadı (Id: 42).", ex.Message);
    }

    [Fact]
    public async Task SearchAsync_FiltersByNumber_AndBlankReturnsAll()
    {
        _env.AddApartment("A-1");
        _env.AddApartment("A-2");
        _env.AddApartment("B-1");

        var found = await _env.ApartmentService.SearchAsync("a-");
        var all = await _env.ApartmentService.SearchAsync("  ");

        Assert.Equal(2, found.Count);
        Assert.Equal(3, all.Count);
    }

    [Fact]
    public async Task UpdateAsync_ChangesDetails()
    {
        var apartment = _env.AddApartment("A-1", 1);

        var dto = await _env.ApartmentService.UpdateAsync(
            apartment.Id, new UpdateApartmentDto("a-10", 4, ApartmentStatus.UnderMaintenance));

        Assert.Equal("A-10", dto.ApartmentNumber);
        Assert.Equal(4, apartment.Floor);
        Assert.Equal(ApartmentStatus.UnderMaintenance, apartment.Status);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task UpdateAsync_KeepingOwnNumber_IsNotDuplicate()
    {
        var apartment = _env.AddApartment("A-1", 1);

        var dto = await _env.ApartmentService.UpdateAsync(apartment.Id, new UpdateApartmentDto("A-1", 2, ApartmentStatus.Vacant));

        Assert.Equal(2, dto.Floor);
    }

    [Fact]
    public async Task UpdateAsync_NumberOfAnotherApartment_ThrowsDuplicate()
    {
        _env.AddApartment("A-1");
        var other = _env.AddApartment("A-2");

        await Assert.ThrowsAsync<DuplicateEntityException>(
            () => _env.ApartmentService.UpdateAsync(other.Id, new UpdateApartmentDto("A-1", 1, ApartmentStatus.Vacant)));
        Assert.Equal("A-2", other.ApartmentNumber);
    }

    [Fact]
    public async Task UpdateAsync_Missing_ThrowsEntityNotFound()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => _env.ApartmentService.UpdateAsync(7, new UpdateApartmentDto("A-1", 1, ApartmentStatus.Vacant)));
    }

    [Fact]
    public async Task DeleteAsync_EmptyApartment_Removes()
    {
        var apartment = _env.AddApartment();

        await _env.ApartmentService.DeleteAsync(apartment.Id);

        Assert.Empty(_env.Db.Apartments);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task DeleteAsync_WithResidents_ThrowsBusinessRule()
    {
        var apartment = _env.AddApartment();
        _env.AddResident(apartment);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() => _env.ApartmentService.DeleteAsync(apartment.Id));

        Assert.Contains("sakinler olduğu için silinemez", ex.Message);
        Assert.Single(_env.Db.Apartments);
    }

    [Fact]
    public async Task DeleteAsync_WithRequestsButNoResidents_ThrowsBusinessRule()
    {
        var oldApartment = _env.AddApartment("A-1");
        var resident = _env.AddResident(oldApartment);
        _env.AddRequest(resident);
        var newApartment = _env.AddApartment("A-2");
        resident.AssignToApartment(newApartment.Id); // sakin taşındı, eski talep eski dairede kaldı

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() => _env.ApartmentService.DeleteAsync(oldApartment.Id));

        Assert.Equal("Bu daireye ait talepler olduğu için silinemez.", ex.Message);
    }

    [Fact]
    public async Task ChangeStatusAsync_ToVacantWhileResidentsExist_ThrowsBusinessRule()
    {
        var apartment = _env.AddApartment(status: ApartmentStatus.Occupied);
        _env.AddResident(apartment);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _env.ApartmentService.ChangeStatusAsync(apartment.Id, ApartmentStatus.Vacant));

        Assert.Equal("Sakini bulunan bir daire 'Boş' durumuna getirilemez.", ex.Message);
        Assert.Equal(ApartmentStatus.Occupied, apartment.Status);
    }

    [Fact]
    public async Task ChangeStatusAsync_ToUnderMaintenance_IsAllowedWithResidents()
    {
        var apartment = _env.AddApartment(status: ApartmentStatus.Occupied);
        _env.AddResident(apartment);

        var dto = await _env.ApartmentService.ChangeStatusAsync(apartment.Id, ApartmentStatus.UnderMaintenance);

        Assert.Equal(ApartmentStatus.UnderMaintenance, dto.Status);
        Assert.Equal("Bakımda", dto.StatusDisplay);
        Assert.Equal(1, dto.ResidentCount);
    }

    [Fact]
    public async Task ChangeStatusAsync_ToOccupiedWithoutResidents_ThrowsBusinessRule()
    {
        var apartment = _env.AddApartment();

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _env.ApartmentService.ChangeStatusAsync(apartment.Id, ApartmentStatus.Occupied));
    }

    [Fact]
    public async Task ChangeStatusAsync_UndefinedEnum_ThrowsValidation()
    {
        var apartment = _env.AddApartment();

        await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.ApartmentService.ChangeStatusAsync(apartment.Id, (ApartmentStatus)99));
    }
}
