using System.Globalization;
using System.IO;
using System.Text;

using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Views;

/// <summary>
/// Raporlar: kategori/öncelik/durum dağılımı, AI kabul oranı, açık yüksek öncelikli talepler ve CSV dışa aktarma.
/// Kullanılan servis: <see cref="IReportService"/> (GetRequestReportAsync, ExportRequestsCsvAsync).
/// </summary>
public partial class ReportsView : ViewBase
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ReportsView()
    {
        InitializeComponent();
        UiTheme.ApplyView(this);
    }

    public ReportsView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
        UiTheme.ApplyView(this);
        foreach (var grid in new[] { gridCategory, gridPriority, gridStatus, gridOpenHigh })
        {
            GridStyler.Apply(grid);
        }
    }

    public override Task RefreshDataAsync() => RunSafeAsync("Rapor yüklenemedi", async () =>
    {
        var report = await Runner.RunAsync<IReportService, RequestReportDto>(s => s.GetRequestReportAsync());

        gridCategory.DataSource = report.CategoryRows.ToList();
        gridPriority.DataSource = report.PriorityRows.ToList();
        gridStatus.DataSource = report.StatusRows.ToList();
        gridOpenHigh.DataSource = report.OpenHighPriority.ToList();

        var acceptance = report.AiAcceptanceRate is { } rate
            ? rate.ToString("P0", CultureInfo.CurrentCulture)
            : "- (henüz AI önerisi alınan talep yok)";
        lblSummary.Text =
            $"Toplam talep: {report.TotalRequests}    |    AI önerisi alınan: {report.AiSuggestedCount}    |    "
            + $"Öneri değiştirilen: {report.AiOverriddenCount}    |    AI öneri kabul oranı: {acceptance}";
        lblGeneratedAt.Text = $"Oluşturulma: {report.GeneratedAt.ToLocalTime():dd.MM.yyyy HH:mm}";
    });

    private async void btnRefresh_Click(object? sender, EventArgs e) => await RefreshDataAsync();

    private async void btnExportCsv_Click(object? sender, EventArgs e)
    {
        saveCsvDialog.FileName = $"talepler_{DateTime.Now:yyyyMMdd_HHmm}.csv";
        if (saveCsvDialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        var path = saveCsvDialog.FileName;
        var exported = await RunSafeAsync("CSV dışa aktarılamadı", async () =>
        {
            var csv = await Runner.RunAsync<IReportService, string>(s => s.ExportRequestsCsvAsync());

            // UTF-8 + BOM: Excel Türkçe karakterleri (ş, ğ, İ) ancak BOM varsa doğru gösterir.
            await File.WriteAllTextAsync(path, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        });

        if (exported)
        {
            MessageBox.Show(FindForm(), $"Talepler CSV olarak kaydedildi:{Environment.NewLine}{path}",
                "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
