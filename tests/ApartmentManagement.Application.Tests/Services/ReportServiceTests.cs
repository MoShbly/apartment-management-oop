using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Tests.Fakes;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Tests.Services;

public class ReportServiceTests
{
    private readonly TestEnvironment _env = new();
    private readonly Resident _resident;

    public ReportServiceTests()
    {
        _resident = _env.AddResident(_env.AddApartment("A-1"), "Ayşe", "Yılmaz");
    }

    [Fact]
    public async Task GetRequestReportAsync_EmptyData_ContainsEveryEnumKeyWithZero()
    {
        var report = await _env.ReportService.GetRequestReportAsync();

        Assert.Equal(0, report.TotalRequests);
        Assert.Equal(Enum.GetValues<RequestCategory>(), report.ByCategory.Keys.Order());
        Assert.Equal(Enum.GetValues<RequestPriority>(), report.ByPriority.Keys.Order());
        Assert.Equal(Enum.GetValues<RequestStatus>(), report.ByStatus.Keys.Order());
        Assert.All(report.ByCategory.Values, count => Assert.Equal(0, count));
        Assert.All(report.CategoryRows, row => Assert.Equal(0, row.Percentage));
        Assert.Null(report.AiAcceptanceRate);
    }

    [Fact]
    public async Task GetRequestReportAsync_GroupsByCategoryPriorityAndStatus()
    {
        _env.AddRequest(_resident, RequestCategory.Elevator, RequestPriority.High);
        _env.AddRequest(_resident, RequestCategory.Elevator, RequestPriority.Low, RequestStatus.Completed);
        _env.AddRequest(_resident, RequestCategory.Plumbing, RequestPriority.High, RequestStatus.InProgress);
        _env.AddRequest(_resident, RequestCategory.Security, RequestPriority.Medium);

        var report = await _env.ReportService.GetRequestReportAsync();

        Assert.Equal(4, report.TotalRequests);
        Assert.Equal(2, report.ByCategory[RequestCategory.Elevator]);
        Assert.Equal(1, report.ByCategory[RequestCategory.Plumbing]);
        Assert.Equal(0, report.ByCategory[RequestCategory.Cleaning]);
        Assert.Equal(2, report.ByPriority[RequestPriority.High]);
        Assert.Equal(2, report.ByStatus[RequestStatus.Pending]);
        Assert.Equal(0, report.ByStatus[RequestStatus.Cancelled]);
        Assert.Equal(report.TotalRequests, report.ByStatus.Values.Sum());
    }

    [Fact]
    public async Task GetRequestReportAsync_RowsHaveTurkishLabelsAndPercentages()
    {
        _env.AddRequest(_resident, RequestCategory.Elevator);
        _env.AddRequest(_resident, RequestCategory.Elevator);
        _env.AddRequest(_resident, RequestCategory.Cleaning);

        var report = await _env.ReportService.GetRequestReportAsync();

        Assert.Equal(Enum.GetValues<RequestCategory>().Length, report.CategoryRows.Count);
        var elevator = report.CategoryRows.Single(r => r.Label == "Asansör");
        Assert.Equal(2, elevator.Count);
        Assert.Equal(66.7, elevator.Percentage);
        Assert.Equal(["Beklemede", "İşlemde", "Tamamlandı", "İptal Edildi"], report.StatusRows.Select(r => r.Label));
    }

    [Fact]
    public async Task GetRequestReportAsync_OpenHighPriority_ExcludesClosedAndOtherPriorities()
    {
        var pending = _env.AddRequest(_resident, priority: RequestPriority.High);
        var inProgress = _env.AddRequest(_resident, priority: RequestPriority.High, status: RequestStatus.InProgress);
        _env.AddRequest(_resident, priority: RequestPriority.High, status: RequestStatus.Completed);
        _env.AddRequest(_resident, priority: RequestPriority.Medium);

        var report = await _env.ReportService.GetRequestReportAsync();

        Assert.Equal([pending.Id, inProgress.Id], report.OpenHighPriority.Select(r => r.Id).Order());
    }

    [Fact]
    public async Task GetRequestReportAsync_AiStatistics()
    {
        _env.AddRequest(_resident, RequestCategory.Elevator, aiCategory: RequestCategory.Elevator, aiConfidence: 0.9f);
        _env.AddRequest(_resident, RequestCategory.Elevator, aiCategory: RequestCategory.Elevator, aiConfidence: 0.8f);
        _env.AddRequest(_resident, RequestCategory.Elevator, aiCategory: RequestCategory.Elevator, aiConfidence: 0.7f);
        _env.AddRequest(_resident, RequestCategory.Plumbing, aiCategory: RequestCategory.Electrical, aiConfidence: 0.4f);
        _env.AddRequest(_resident, RequestCategory.Other);

        var report = await _env.ReportService.GetRequestReportAsync();

        Assert.Equal(4, report.AiSuggestedCount);
        Assert.Equal(1, report.AiOverriddenCount);
        Assert.Equal(0.75, report.AiAcceptanceRate);
    }

    [Fact]
    public async Task ExportRequestsCsvAsync_HasHeaderAndOneRowPerRequest()
    {
        _env.AddRequest(_resident);
        _env.AddRequest(_resident);

        var csv = await _env.ReportService.ExportRequestsCsvAsync();
        var lines = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lines.Length);
        Assert.StartsWith("\"Id\";\"Başlık\";\"Açıklama\";\"Kategori\"", lines[0]);
        Assert.Contains("\"Ayşe Yılmaz\";\"A-1\"", lines[1]);
        Assert.Contains("\"Asansör\"", lines[1]);
    }

    [Fact]
    public async Task ExportRequestsCsvAsync_EscapesQuotesCommasAndNewLines()
    {
        _env.AddRequest(_resident, title: "Kapı \"kilitli\", açılmıyor",
            description: "Birinci satır,\nikinci satır \"tırnak\"");

        var csv = await _env.ReportService.ExportRequestsCsvAsync();

        Assert.Contains("\"Kapı \"\"kilitli\"\", açılmıyor\"", csv);
        Assert.Contains("\"Birinci satır,\nikinci satır \"\"tırnak\"\"\"", csv);
    }

    [Fact]
    public async Task ExportRequestsCsvAsync_NeutralizesFormulaInjection()
    {
        _env.AddRequest(_resident, title: "=HYPERLINK(\"x\")", description: "Açıklama metni burada.");

        var csv = await _env.ReportService.ExportRequestsCsvAsync();

        Assert.Contains("\"'=HYPERLINK(\"\"x\"\")\"", csv);
    }

    [Fact]
    public async Task ExportRequestsCsvAsync_WithAiData_WritesConfidenceAndOverrideFlag()
    {
        _env.AddRequest(_resident, RequestCategory.Plumbing, aiCategory: RequestCategory.Electrical, aiConfidence: 0.85f);

        var csv = await _env.ReportService.ExportRequestsCsvAsync();

        Assert.Contains("\"Elektrik\";\"%85\";\"Evet\"", csv);
    }

    [Fact]
    public async Task ExportRequestsCsvAsync_WithFilter_ExportsOnlyMatching()
    {
        _env.AddRequest(_resident, RequestCategory.Elevator);
        _env.AddRequest(_resident, RequestCategory.Cleaning, title: "Merdiven kirli");

        var csv = await _env.ReportService.ExportRequestsCsvAsync(new RequestFilterDto(Category: RequestCategory.Cleaning));
        var lines = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(2, lines.Length);
        Assert.Contains("Merdiven kirli", lines[1]);
    }
}
