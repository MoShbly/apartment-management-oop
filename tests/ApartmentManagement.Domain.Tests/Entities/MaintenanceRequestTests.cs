using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.Tests.Entities;

public class MaintenanceRequestTests
{
    [Fact]
    public void Constructor_WithValidData_StartsPendingWithoutUpdatedAt()
    {
        var request = TestData.Request();

        Assert.Equal("Asansör çalışmıyor", request.Title);
        Assert.Equal(RequestCategory.Elevator, request.Category);
        Assert.Equal(RequestPriority.High, request.Priority);
        Assert.Equal(RequestStatus.Pending, request.Status);
        Assert.Equal(1, request.ResidentId);
        Assert.Equal(1, request.ApartmentId);
        Assert.Null(request.UpdatedAt);
        Assert.True(request.IsOpen);
    }

    [Theory]
    [InlineData("", "Geçerli açıklama", "Talep başlığı boş olamaz.")]
    [InlineData("ab", "Geçerli açıklama", "Talep başlığı 3 ile 100 karakter arasında olmalıdır.")]
    [InlineData("Geçerli başlık", "  ", "Talep açıklaması boş olamaz.")]
    [InlineData("Geçerli başlık", "kısa", "Talep açıklaması 5 ile 1000 karakter arasında olmalıdır.")]
    public void Constructor_WithInvalidText_ThrowsWithTurkishMessage(string title, string description, string expected)
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => new MaintenanceRequest(title, description, RequestCategory.Other, RequestPriority.Low, 1, 1));

        Assert.Equal(expected, ex.Message);
    }

    [Fact]
    public void Constructor_WithTooLongTitle_Throws()
    {
        Assert.Throws<DomainValidationException>(
            () => new MaintenanceRequest(new string('x', 101), "Geçerli açıklama", RequestCategory.Other, RequestPriority.Low, 1, 1));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    public void Constructor_WithInvalidForeignKeys_Throws(int residentId, int apartmentId)
    {
        Assert.Throws<DomainValidationException>(
            () => new MaintenanceRequest("Başlık", "Geçerli açıklama", RequestCategory.Other, RequestPriority.Low, residentId, apartmentId));
    }

    [Fact]
    public void Constructor_WithUndefinedCategory_Throws()
    {
        Assert.Throws<DomainValidationException>(
            () => new MaintenanceRequest("Başlık", "Geçerli açıklama", (RequestCategory)42, RequestPriority.Low, 1, 1));
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(1.1f)]
    [InlineData(float.NaN)]
    public void Constructor_WithAiConfidenceOutOfRange_Throws(float confidence)
    {
        var ex = Assert.Throws<DomainValidationException>(() => TestData.Request(RequestCategory.Elevator, confidence));

        Assert.Equal(nameof(MaintenanceRequest.AiConfidence), ex.FieldName);
    }

    [Fact]
    public void Constructor_WithAiConfidenceButNoCategory_Throws()
    {
        Assert.Throws<DomainValidationException>(() => TestData.Request(null, 0.8f));
    }

    // --- Durum geçiş matrisi (izin verilenler) ---
    [Theory]
    [InlineData(RequestStatus.Pending, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Pending, RequestStatus.Cancelled)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Completed)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Cancelled)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Pending)]
    public void ChangeStatus_AllowedTransition_ChangesStatusAndSetsUpdatedAt(RequestStatus from, RequestStatus to)
    {
        var request = TestData.RequestIn(from);
        var before = DateTime.UtcNow;

        request.ChangeStatus(to);

        Assert.Equal(to, request.Status);
        Assert.NotNull(request.UpdatedAt);
        Assert.InRange(request.UpdatedAt!.Value, before, DateTime.UtcNow);
    }

    // --- Durum geçiş matrisi (yasak olanlar) ---
    [Theory]
    [InlineData(RequestStatus.Pending, RequestStatus.Completed)]
    [InlineData(RequestStatus.Completed, RequestStatus.Pending)]
    [InlineData(RequestStatus.Completed, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Completed, RequestStatus.Cancelled)]
    [InlineData(RequestStatus.Cancelled, RequestStatus.Pending)]
    [InlineData(RequestStatus.Cancelled, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Cancelled, RequestStatus.Completed)]
    public void ChangeStatus_ForbiddenTransition_ThrowsAndKeepsStatus(RequestStatus from, RequestStatus to)
    {
        var request = TestData.RequestIn(from);

        var ex = Assert.Throws<InvalidStatusTransitionException>(() => request.ChangeStatus(to));

        Assert.Equal(from, ex.From);
        Assert.Equal(to, ex.To);
        Assert.Equal(from, request.Status);
    }

    [Fact]
    public void ChangeStatus_FromCompleted_HasTurkishMessage()
    {
        var request = TestData.RequestIn(RequestStatus.Completed);

        var ex = Assert.Throws<InvalidStatusTransitionException>(() => request.ChangeStatus(RequestStatus.Pending));

        Assert.Equal("Tamamlanan bir talebin durumu değiştirilemez.", ex.Message);
    }

    [Fact]
    public void ChangeStatus_PendingToCompleted_HasDescriptiveTurkishMessage()
    {
        var request = TestData.Request();

        var ex = Assert.Throws<InvalidStatusTransitionException>(() => request.ChangeStatus(RequestStatus.Completed));

        Assert.Equal("'Beklemede' durumundaki bir talep 'Tamamlandı' durumuna geçirilemez.", ex.Message);
    }

    [Theory]
    [InlineData(RequestStatus.Pending)]
    [InlineData(RequestStatus.Completed)]
    [InlineData(RequestStatus.Cancelled)]
    public void ChangeStatus_ToSameStatus_IsNoOp(RequestStatus status)
    {
        var request = TestData.RequestIn(status);
        var updatedAt = request.UpdatedAt;

        request.ChangeStatus(status);

        Assert.Equal(status, request.Status);
        Assert.Equal(updatedAt, request.UpdatedAt);
    }

    [Fact]
    public void ChangeStatus_WithUndefinedValue_ThrowsValidation()
    {
        var request = TestData.Request();

        Assert.Throws<DomainValidationException>(() => request.ChangeStatus((RequestStatus)99));
    }

    [Fact]
    public void GetAllowedTransitions_ReturnsRulesForEachStatus()
    {
        Assert.Equal([RequestStatus.InProgress, RequestStatus.Cancelled], MaintenanceRequest.GetAllowedTransitions(RequestStatus.Pending));
        Assert.Empty(MaintenanceRequest.GetAllowedTransitions(RequestStatus.Completed));
        Assert.Empty(MaintenanceRequest.GetAllowedTransitions(RequestStatus.Cancelled));
    }

    [Fact]
    public void IsOpen_IsFalseForFinalStatuses()
    {
        Assert.True(TestData.RequestIn(RequestStatus.InProgress).IsOpen);
        Assert.False(TestData.RequestIn(RequestStatus.Completed).IsOpen);
        Assert.False(TestData.RequestIn(RequestStatus.Cancelled).IsOpen);
    }

    [Fact]
    public void UpdateDetails_ChangesFieldsAndSetsUpdatedAt()
    {
        var request = TestData.Request();

        request.UpdateDetails("Musluk damlatıyor", "Mutfak musluğu sürekli damlatıyor.", RequestCategory.Plumbing, RequestPriority.Low);

        Assert.Equal("Musluk damlatıyor", request.Title);
        Assert.Equal(RequestCategory.Plumbing, request.Category);
        Assert.Equal(RequestPriority.Low, request.Priority);
        Assert.NotNull(request.UpdatedAt);
    }

    [Fact]
    public void UpdateDetails_WithInvalidDescription_DoesNotPartiallyUpdate()
    {
        var request = TestData.Request();

        Assert.Throws<DomainValidationException>(
            () => request.UpdateDetails("Yeni başlık", "", RequestCategory.Plumbing, RequestPriority.Low));

        Assert.Equal("Asansör çalışmıyor", request.Title);
        Assert.Equal(RequestCategory.Elevator, request.Category);
        Assert.Null(request.UpdatedAt);
    }

    [Fact]
    public void IsAiSuggestionOverridden_FalseWhenNoSuggestion()
    {
        Assert.False(TestData.Request().IsAiSuggestionOverridden);
    }

    [Fact]
    public void IsAiSuggestionOverridden_FalseWhenUserAcceptsSuggestion()
    {
        var request = TestData.Request(RequestCategory.Elevator, 0.9f);

        Assert.False(request.IsAiSuggestionOverridden);
        Assert.Equal(0.9f, request.AiConfidence);
    }

    [Fact]
    public void IsAiSuggestionOverridden_TrueWhenUserChoosesDifferentCategory()
    {
        var request = TestData.Request(RequestCategory.Electrical, 0.6f);

        Assert.True(request.IsAiSuggestionOverridden);
    }

    [Fact]
    public void IsAiSuggestionOverridden_BecomesTrueAfterCategoryEdit()
    {
        var request = TestData.Request(RequestCategory.Elevator, 0.9f);

        request.UpdateDetails(request.Title, request.Description, RequestCategory.Electrical, request.Priority);

        Assert.True(request.IsAiSuggestionOverridden);
    }

    [Fact]
    public void RecordAiSuggestion_StoresSuggestionAndSetsUpdatedAt()
    {
        var request = TestData.Request();

        request.RecordAiSuggestion(RequestCategory.Electrical, 0.75f);

        Assert.Equal(RequestCategory.Electrical, request.AiSuggestedCategory);
        Assert.Equal(0.75f, request.AiConfidence);
        Assert.NotNull(request.UpdatedAt);
    }

    [Fact]
    public void ToString_ContainsTitleAndTurkishStatus()
    {
        Assert.Equal("#0 Asansör çalışmıyor [Beklemede]", TestData.Request().ToString());
    }
}
