using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Tests.Fakes;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Tests.Services;

public class MaintenanceRequestServiceTests
{
    private readonly TestEnvironment _env = new();
    private readonly Resident _resident;
    private readonly Apartment _apartment;

    public MaintenanceRequestServiceTests()
    {
        _apartment = _env.AddApartment("B-7", status: ApartmentStatus.Occupied);
        _resident = _env.AddResident(_apartment, "Ayşe", "Yılmaz");
    }

    private CreateMaintenanceRequestDto NewRequest(
        RequestCategory category = RequestCategory.Plumbing,
        RequestCategory? aiCategory = null,
        float? aiConfidence = null) =>
        new("Mutfakta su kaçağı", "Lavabonun altından su sızıyor.", category, RequestPriority.High,
            _resident.Id, aiCategory, aiConfidence);

    [Fact]
    public async Task CreateAsync_DerivesApartmentFromResident_AndStartsPending()
    {
        var dto = await _env.RequestService.CreateAsync(NewRequest());

        Assert.True(dto.Id > 0);
        Assert.Equal(_apartment.Id, dto.ApartmentId);
        Assert.Equal("B-7", dto.ApartmentNumber);
        Assert.Equal("Ayşe Yılmaz", dto.ResidentFullName);
        Assert.Equal(RequestStatus.Pending, dto.Status);
        Assert.Equal("Beklemede", dto.StatusDisplay);
        Assert.Equal("Su Tesisatı", dto.CategoryDisplay);
        Assert.Equal("Yüksek", dto.PriorityDisplay);
        Assert.True(dto.IsOpen);
        Assert.Equal([RequestStatus.InProgress, RequestStatus.Cancelled], dto.AllowedNextStatuses);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task CreateAsync_AiSuggestionAccepted_IsNotOverridden()
    {
        var dto = await _env.RequestService.CreateAsync(NewRequest(RequestCategory.Plumbing, RequestCategory.Plumbing, 0.87f));

        Assert.Equal(RequestCategory.Plumbing, dto.AiSuggestedCategory);
        Assert.Equal(0.87f, dto.AiConfidence);
        Assert.False(dto.IsAiSuggestionOverridden);
    }

    [Fact]
    public async Task CreateAsync_UserOverridesAiSuggestion_OverrideIsVisible()
    {
        var dto = await _env.RequestService.CreateAsync(NewRequest(RequestCategory.Plumbing, RequestCategory.Electrical, 0.55f));

        Assert.Equal(RequestCategory.Plumbing, dto.Category);
        Assert.Equal(RequestCategory.Electrical, dto.AiSuggestedCategory);
        Assert.Equal("Elektrik", dto.AiSuggestedCategoryDisplay);
        Assert.True(dto.IsAiSuggestionOverridden);
        Assert.True(_env.Db.Requests.Single().IsAiSuggestionOverridden);
    }

    [Fact]
    public async Task CreateAsync_WithoutAi_HasNoAiFields()
    {
        var dto = await _env.RequestService.CreateAsync(NewRequest());

        Assert.Null(dto.AiSuggestedCategory);
        Assert.Null(dto.AiConfidence);
        Assert.False(dto.IsAiSuggestionOverridden);
    }

    [Fact]
    public async Task CreateAsync_MissingResident_ThrowsEntityNotFound()
    {
        var dto = NewRequest() with { ResidentId = 999 };

        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => _env.RequestService.CreateAsync(dto));

        Assert.Equal("Sakin", ex.EntityName);
        Assert.Empty(_env.Db.Requests);
    }

    [Fact]
    public async Task CreateAsync_NoResidentSelected_ThrowsValidation()
    {
        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.RequestService.CreateAsync(NewRequest() with { ResidentId = 0 }));

        Assert.Equal("Lütfen talebi bildiren sakini seçiniz.", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_TooShortTitle_DomainValidationBubblesUp()
    {
        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.RequestService.CreateAsync(NewRequest() with { Title = "ab" }));

        Assert.Equal("Title", ex.FieldName);
    }

    [Fact]
    public async Task ChangeStatusAsync_ValidTransition_UpdatesStatus()
    {
        var request = _env.AddRequest(_resident);

        var dto = await _env.RequestService.ChangeStatusAsync(request.Id, RequestStatus.InProgress);

        Assert.Equal(RequestStatus.InProgress, dto.Status);
        Assert.Equal("İşlemde", dto.StatusDisplay);
        Assert.NotNull(dto.UpdatedAt);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task ChangeStatusAsync_FromCompleted_ThrowsInvalidStatusTransition()
    {
        var request = _env.AddRequest(_resident, status: RequestStatus.Completed);

        var ex = await Assert.ThrowsAsync<InvalidStatusTransitionException>(
            () => _env.RequestService.ChangeStatusAsync(request.Id, RequestStatus.Pending));

        Assert.Equal("Tamamlanan bir talebin durumu değiştirilemez.", ex.Message);
        Assert.Equal(0, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task ChangeStatusAsync_PendingToCompleted_ThrowsInvalidStatusTransition()
    {
        var request = _env.AddRequest(_resident);

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(
            () => _env.RequestService.ChangeStatusAsync(request.Id, RequestStatus.Completed));
        Assert.Equal(RequestStatus.Pending, request.Status);
    }

    [Fact]
    public async Task ChangeStatusAsync_Missing_ThrowsEntityNotFound()
    {
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => _env.RequestService.ChangeStatusAsync(404, RequestStatus.InProgress));

        Assert.Equal("Talep bulunamadı (Id: 404).", ex.Message);
    }

    [Fact]
    public async Task UpdateAsync_OpenRequest_UpdatesDetails()
    {
        var request = _env.AddRequest(_resident);

        var dto = await _env.RequestService.UpdateAsync(request.Id,
            new UpdateMaintenanceRequestDto("Asansör sesli çalışıyor", "Asansör kapısı gıcırdıyor.", RequestCategory.Elevator, RequestPriority.Low));

        Assert.Equal("Asansör sesli çalışıyor", dto.Title);
        Assert.Equal(RequestPriority.Low, dto.Priority);
        Assert.Equal("B-7", dto.ApartmentNumber);
    }

    [Theory]
    [InlineData(RequestStatus.Completed)]
    [InlineData(RequestStatus.Cancelled)]
    public async Task UpdateAsync_ClosedRequest_ThrowsBusinessRule(RequestStatus status)
    {
        var request = _env.AddRequest(_resident, status: status);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _env.RequestService.UpdateAsync(request.Id,
            new UpdateMaintenanceRequestDto("Yeni başlık", "Yeni açıklama metni.", RequestCategory.Other, RequestPriority.Low)));
    }

    [Fact]
    public async Task DeleteAsync_RemovesRequest()
    {
        var request = _env.AddRequest(_resident);

        await _env.RequestService.DeleteAsync(request.Id);

        Assert.Empty(_env.Db.Requests);
        Assert.Equal(1, _env.UnitOfWork.SaveCalls);
    }

    [Fact]
    public async Task DeleteAsync_Missing_ThrowsEntityNotFound()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _env.RequestService.DeleteAsync(3));
    }

    [Fact]
    public async Task FilterAsync_CombinesCriteria_AndTrimsSearchText()
    {
        _env.AddRequest(_resident, RequestCategory.Elevator, RequestPriority.High, title: "Asansör durdu");
        _env.AddRequest(_resident, RequestCategory.Elevator, RequestPriority.Low, title: "Asansör ışığı");
        _env.AddRequest(_resident, RequestCategory.Cleaning, RequestPriority.High, title: "Merdiven kirli",
            description: "Merdivenler temizlenmedi.");

        var result = await _env.RequestService.FilterAsync(
            new RequestFilterDto(RequestCategory.Elevator, RequestPriority.High, SearchText: "  durdu "));

        Assert.Equal("Asansör durdu", Assert.Single(result).Title);
        Assert.Equal("durdu", _env.RequestRepository.LastFilter?.SearchText);
    }

    [Fact]
    public async Task FilterAsync_BlankSearchText_IsIgnored()
    {
        _env.AddRequest(_resident);
        _env.AddRequest(_resident, status: RequestStatus.InProgress);

        var result = await _env.RequestService.FilterAsync(new RequestFilterDto(Status: RequestStatus.InProgress, SearchText: "   "));

        Assert.Single(result);
        Assert.Null(_env.RequestRepository.LastFilter?.SearchText);
    }

    [Fact]
    public async Task SearchAsync_FindsByDescription()
    {
        _env.AddRequest(_resident, description: "Otopark kapısı açılmıyor.", category: RequestCategory.Security);
        _env.AddRequest(_resident);

        var result = await _env.RequestService.SearchAsync("otopark");

        Assert.Equal(RequestCategory.Security, Assert.Single(result).Category);
    }

    [Fact]
    public async Task GetAllAsync_NewestFirst_WithResidentAndApartmentNames()
    {
        var first = _env.AddRequest(_resident);
        var second = _env.AddRequest(_resident);

        var result = await _env.RequestService.GetAllAsync();

        Assert.Equal([second.Id, first.Id], result.Select(r => r.Id));
        Assert.All(result, r => Assert.Equal("Ayşe Yılmaz", r.ResidentFullName));
    }

    [Fact]
    public async Task SuggestClassificationAsync_DelegatesTrimmedDescriptionToAi()
    {
        var result = await _env.RequestService.SuggestClassificationAsync("  Asansör 3. katta kaldı  ");

        Assert.Equal(1, _env.Classifier.CallCount);
        Assert.Equal("Asansör 3. katta kaldı", _env.Classifier.LastDescription);
        Assert.Same(_env.Classifier.Result, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abcd")]
    public async Task SuggestClassificationAsync_TooShort_ThrowsAndDoesNotCallAi(string description)
    {
        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => _env.RequestService.SuggestClassificationAsync(description));

        Assert.Equal("Yapay zekâ önerisi için en az 5 karakterlik bir açıklama giriniz.", ex.Message);
        Assert.Equal(0, _env.Classifier.CallCount);
    }

    [Fact]
    public async Task AcceptOrOverrideFlow_SuggestThenCreateWithDifferentCategory()
    {
        var suggestion = await _env.RequestService.SuggestClassificationAsync("Asansör kapısı kapanmıyor");

        var dto = await _env.RequestService.CreateAsync(new CreateMaintenanceRequestDto(
            "Asansör kapısı", "Asansör kapısı kapanmıyor", RequestCategory.Security, suggestion.SuggestedPriority,
            _resident.Id, suggestion.PredictedCategory, suggestion.CategoryConfidence));

        Assert.Equal(RequestCategory.Elevator, dto.AiSuggestedCategory);
        Assert.True(dto.IsAiSuggestionOverridden);
    }
}
