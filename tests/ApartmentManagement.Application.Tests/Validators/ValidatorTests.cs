using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Validators;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Tests.Validators;

public class ValidatorTests
{
    [Fact]
    public void ApartmentValidator_NullDto_ThrowsArgumentNull()
    {
        Assert.Throws<ArgumentNullException>(() => ApartmentValidator.Validate((CreateApartmentDto)null!));
    }

    [Fact]
    public void ApartmentValidator_NormalizeNumber_TrimsAndUppercases()
    {
        Assert.Equal("A-3", ApartmentValidator.NormalizeNumber("  a-3 "));
    }

    [Fact]
    public void ResidentValidator_UpdateWithoutApartment_ThrowsTurkishMessage()
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => ResidentValidator.Validate(new UpdateResidentDto("Ali", "Veli", "05551112233", null, 0)));

        Assert.Equal("ApartmentId", ex.FieldName);
    }

    [Fact]
    public void MaintenanceRequestValidator_Description_ReturnsTrimmedText()
    {
        Assert.Equal("Su kaçağı var", MaintenanceRequestValidator.ValidateDescriptionForSuggestion("  Su kaçağı var "));
    }

    [Fact]
    public void MaintenanceRequestValidator_NullDescription_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => MaintenanceRequestValidator.ValidateDescriptionForSuggestion(null));

        Assert.Equal("Description", ex.FieldName);
    }

    [Fact]
    public void MaintenanceRequestValidator_ValidCreateDto_DoesNotThrow()
    {
        var dto = new CreateMaintenanceRequestDto("Başlık", "Açıklama metni", RequestCategory.Other, RequestPriority.Low, 1);

        var ex = Record.Exception(() => MaintenanceRequestValidator.Validate(dto));

        Assert.Null(ex);
    }
}
