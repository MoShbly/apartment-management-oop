using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.Tests.Exceptions;

public class DomainExceptionTests
{
    [Fact]
    public void AllDomainExceptions_CanBeCaughtAsDomainException()
    {
        DomainException[] exceptions =
        [
            new DomainValidationException("Field", "Hata."),
            new InvalidStatusTransitionException(RequestStatus.Completed, RequestStatus.Pending),
            new EntityNotFoundException("Daire", 5),
            new DuplicateEntityException("Daire", "A-1"),
            new BusinessRuleException("Sakini bulunan bir daire silinemez.")
        ];

        Assert.All(exceptions, ex => Assert.False(string.IsNullOrWhiteSpace(ex.Message)));
        Assert.True(typeof(DomainException).IsAbstract);
    }

    [Fact]
    public void CatchDomainException_CatchesValidationFromEntity()
    {
        string? caughtMessage = null;
        try
        {
            _ = new Apartment("", 1);
        }
        catch (DomainException ex)
        {
            caughtMessage = ex.Message;
        }

        Assert.Equal("Daire numarası boş olamaz.", caughtMessage);
    }

    [Fact]
    public void EntityNotFoundException_HasTurkishMessageAndData()
    {
        var ex = new EntityNotFoundException("Daire", 5);

        Assert.Equal("Daire bulunamadı (Id: 5).", ex.Message);
        Assert.Equal("Daire", ex.EntityName);
        Assert.Equal(5, ex.EntityId);
    }

    [Fact]
    public void DuplicateEntityException_HasTurkishMessageAndData()
    {
        var ex = new DuplicateEntityException("Daire", "A-1");

        Assert.Equal("Daire zaten kayıtlı: A-1.", ex.Message);
        Assert.Equal("A-1", ex.Key);
    }

    [Fact]
    public void CancelledTransition_HasTurkishMessage()
    {
        var ex = new InvalidStatusTransitionException(RequestStatus.Cancelled, RequestStatus.Pending);

        Assert.Equal("İptal edilen bir talebin durumu değiştirilemez.", ex.Message);
    }
}
