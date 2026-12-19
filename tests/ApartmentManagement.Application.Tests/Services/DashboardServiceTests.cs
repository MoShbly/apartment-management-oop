using ApartmentManagement.Application.Tests.Fakes;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Tests.Services;

public class DashboardServiceTests
{
    private readonly TestEnvironment _env = new();

    [Fact]
    public async Task GetSummaryAsync_EmptyDatabase_AllZero()
    {
        var summary = await _env.DashboardService.GetSummaryAsync();

        Assert.Equal(0, summary.TotalApartments);
        Assert.Equal(0, summary.TotalRequests);
        Assert.Equal(0, summary.OpenRequests);
    }

    [Fact]
    public async Task GetSummaryAsync_CountsRealData()
    {
        var a1 = _env.AddApartment("A-1");
        _env.AddApartment("A-2");
        var resident = _env.AddResident(a1);
        _env.AddResident(a1, "Can", "Demir");
        _env.AddRequest(resident, priority: RequestPriority.High);
        _env.AddRequest(resident, status: RequestStatus.InProgress);
        _env.AddRequest(resident, priority: RequestPriority.High, status: RequestStatus.Completed);
        _env.AddRequest(resident, status: RequestStatus.Cancelled);

        var summary = await _env.DashboardService.GetSummaryAsync();

        Assert.Equal(2, summary.TotalApartments);
        Assert.Equal(2, summary.TotalResidents);
        Assert.Equal(4, summary.TotalRequests);
        Assert.Equal(1, summary.PendingRequests);
        Assert.Equal(1, summary.InProgressRequests);
        Assert.Equal(1, summary.CompletedRequests);
        Assert.Equal(1, summary.HighPriorityRequests); // tamamlanan yüksek öncelikli talep sayılmaz
        Assert.Equal(2, summary.OpenRequests);
    }
}
