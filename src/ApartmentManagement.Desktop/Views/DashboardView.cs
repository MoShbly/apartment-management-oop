using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Views;

/// <summary>Gösterge paneli: <see cref="IDashboardService.GetSummaryAsync"/> sonucunu kartlarda gösterir.</summary>
public partial class DashboardView : ViewBase
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public DashboardView()
    {
        InitializeComponent();
    }

    public DashboardView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
    }

    public override Task RefreshDataAsync() => RunSafeAsync("Gösterge paneli yüklenemedi", async () =>
    {
        var summary = await Runner.RunAsync<IDashboardService, DashboardSummaryDto>(s => s.GetSummaryAsync());

        cardApartments.SetValue(summary.TotalApartments);
        cardResidents.SetValue(summary.TotalResidents);
        cardRequests.SetValue(summary.TotalRequests);
        cardOpen.SetValue(summary.OpenRequests);
        cardPending.SetValue(summary.PendingRequests);
        cardInProgress.SetValue(summary.InProgressRequests);
        cardCompleted.SetValue(summary.CompletedRequests);
        cardHighPriority.SetValue(summary.HighPriorityRequests);
        lblLastUpdated.Text = $"Son güncelleme: {DateTime.Now:HH:mm:ss}";
    });

    private async void btnRefresh_Click(object? sender, EventArgs e) => await RefreshDataAsync();
}
