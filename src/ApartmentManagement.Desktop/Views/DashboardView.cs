using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Desktop.Controls;

#if USE_DEVEXPRESS
using DevExpress.XtraCharts;
#endif

namespace ApartmentManagement.Desktop.Views;

/// <summary>Gösterge paneli: <see cref="IDashboardService.GetSummaryAsync"/> sonucunu kartlarda gösterir.</summary>
public partial class DashboardView : ViewBase
{
#if USE_DEVEXPRESS
    private ChartControl? _categoryChart;
    private ChartControl? _statusChart;
#else
    private DistributionChart? _categoryChart;
    private DistributionChart? _statusChart;
#endif
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public DashboardView()
    {
        InitializeComponent();
        UiTheme.ApplyView(this);
        InitializeCharts();
        ConfigureCards();
    }

    public DashboardView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
        UiTheme.ApplyView(this);
        InitializeCharts();
        ConfigureCards();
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
        var report = await Runner.RunAsync<IReportService, RequestReportDto>(s => s.GetRequestReportAsync());
        UpdateChart(_categoryChart!, "Kategoriye göre", report.CategoryRows);
        UpdateChart(_statusChart!, "Duruma göre", report.StatusRows);
        LayoutDashboard();
        lblLastUpdated.Text = $"Son güncelleme: {DateTime.Now:HH:mm:ss}";
    });

    private void ConfigureCards()
    {
        foreach (var card in flowCards.Controls.OfType<StatCard>())
            card.Margin = new Padding(6);

        cardApartments.AccentColor = UiTheme.Teal;
        cardResidents.AccentColor = UiTheme.Teal;
        cardRequests.AccentColor = UiTheme.Teal;
        cardOpen.AccentColor = UiTheme.Amber;
        cardPending.AccentColor = UiTheme.Amber;
        cardInProgress.AccentColor = Color.FromArgb(51, 102, 158);
        cardCompleted.AccentColor = UiTheme.Teal;
        cardHighPriority.AccentColor = UiTheme.Danger;
        flowCards.SizeChanged += (_, _) => LayoutDashboard();
        LayoutDashboard();
    }

    private void LayoutDashboard()
    {
        if (_categoryChart is null || _statusChart is null) return;
        int available = Math.Max(200, flowCards.ClientSize.Width - flowCards.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
        int columns = available >= 820 ? 4 : available >= 600 ? 3 : available >= 390 ? 2 : 1;
        int cardWidth = Math.Max(170, available / columns - 12);
        int chartWidth = Math.Max(220, available >= 760 ? available / 2 - 12 : available - 12);
        flowCards.SuspendLayout();
        foreach (var card in flowCards.Controls.OfType<StatCard>())
            card.Size = new Size(cardWidth, 120);
#if USE_DEVEXPRESS
        _categoryChart.Size = new Size(chartWidth, 330);
        _statusChart.Size = new Size(chartWidth, 330);
#else
        int height = Math.Max(_categoryChart.RecommendedHeight, _statusChart.RecommendedHeight);
        _categoryChart.Size = new Size(chartWidth, height);
        _statusChart.Size = new Size(chartWidth, height);
#endif
        flowCards.ResumeLayout();
    }

    private void InitializeCharts()
    {
#if USE_DEVEXPRESS
        _categoryChart = CreateChart("Talep kategorileri");
        _statusChart = CreateChart("Talep durumları");
#else
        _categoryChart = new DistributionChart("Talep kategorileri");
        _statusChart = new DistributionChart("Talep durumları");
#endif
        _categoryChart.Margin = new Padding(6);
        _statusChart.Margin = new Padding(6);
        flowCards.Controls.Add(_categoryChart);
        flowCards.Controls.Add(_statusChart);
    }

#if USE_DEVEXPRESS
    private static ChartControl CreateChart(string title)
    {
        var chart = new ChartControl { Size = new Size(425, 315), Margin = new Padding(5) };
        chart.Titles.Add(new ChartTitle { Text = title });
        chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        return chart;
    }

    private static void UpdateChart(ChartControl chart, string seriesName, IEnumerable<ReportRowDto> rows)
    {
        chart.Series.Clear();
        var series = new Series(seriesName, ViewType.Bar);
        foreach (var row in rows)
        {
            series.Points.Add(new SeriesPoint(row.Label, new double[] { row.Count }));
        }

        chart.Series.Add(series);
        if (chart.Diagram is XYDiagram diagram)
        {
            diagram.Rotated = true;
        }
    }
#else
    private static void UpdateChart(DistributionChart chart, string seriesName, IEnumerable<ReportRowDto> rows)
        => chart.SetRows(rows);
#endif

    private async void btnRefresh_Click(object? sender, EventArgs e) => await RefreshDataAsync();
}
