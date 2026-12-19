using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Desktop.Forms;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Desktop.Views;

/// <summary>
/// Arıza talepleri: filtreleme, CRUD ve durum değiştirme. Kullanılan servis: <see cref="IMaintenanceRequestService"/>
/// (FilterAsync, CreateAsync/UpdateAsync/SuggestClassificationAsync [RequestEditForm içinde], DeleteAsync, ChangeStatusAsync).
/// İzin verilen sonraki durumlar arayüzde hesaplanmaz; DTO'daki AllowedNextStatuses listesi (Domain kuralı) kullanılır.
/// </summary>
public partial class MaintenanceRequestsView : ViewBase
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public MaintenanceRequestsView()
    {
        InitializeComponent();
    }

    public MaintenanceRequestsView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
        GridStyler.Apply(gridRequests);
        ResetFilterControls();
    }

    private MaintenanceRequestDto? SelectedRequest => gridRequests.GetSelected<MaintenanceRequestDto>();

    public override Task RefreshDataAsync() => RunSafeAsync("Talepler yüklenemedi", async () =>
    {
        var filter = BuildFilter();
        var requests = await Runner.RunAsync<IMaintenanceRequestService, IReadOnlyList<MaintenanceRequestDto>>(
            s => s.FilterAsync(filter));
        gridRequests.DataSource = requests.ToList();
        lblCount.Text = $"Toplam: {requests.Count}";
        ShowSelectedDescription();
    });

    private RequestFilterDto BuildFilter()
    {
        cmbCategory.TryGetSelectedValue<RequestCategory?>(out var category);
        cmbPriority.TryGetSelectedValue<RequestPriority?>(out var priority);
        cmbStatus.TryGetSelectedValue<RequestStatus?>(out var status);
        var search = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text;
        return new RequestFilterDto(category, priority, status, search);
    }

    private void ResetFilterControls()
    {
        cmbCategory.SetOptions(EnumOptions.WithAll(EnumOptions.Categories()));
        cmbPriority.SetOptions(EnumOptions.WithAll(EnumOptions.Priorities()));
        cmbStatus.SetOptions(EnumOptions.WithAll(EnumOptions.Statuses()));
        txtSearch.Clear();
    }

    private void ShowSelectedDescription() => txtDescription.Text = SelectedRequest?.Description ?? string.Empty;

    private void gridRequests_SelectionChanged(object? sender, EventArgs e) => ShowSelectedDescription();

    private async void btnFilter_Click(object? sender, EventArgs e) => await RefreshDataAsync();

    private async void btnClearFilter_Click(object? sender, EventArgs e)
    {
        ResetFilterControls();
        await RefreshDataAsync();
    }

    private async void btnRefresh_Click(object? sender, EventArgs e) => await RefreshDataAsync();

    private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await RefreshDataAsync();
        }
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        using var dialog = new RequestEditForm(Runner, existing: null);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnEdit_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void gridRequests_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await EditSelectedAsync();
        }
    }

    private async Task EditSelectedAsync()
    {
        if (SelectedRequest is not { } request)
        {
            ShowSelectionHint("talep");
            return;
        }

        using var dialog = new RequestEditForm(Runner, request);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedRequest is not { } request)
        {
            ShowSelectionHint("talep");
            return;
        }

        if (!Confirm($"#{request.Id} '{request.Title}' talebi silinsin mi?"))
        {
            return;
        }

        var deleted = await RunSafeAsync("Talep silinemedi", () =>
            Runner.RunAsync<IMaintenanceRequestService>(s => s.DeleteAsync(request.Id)));
        if (deleted)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnChangeStatus_Click(object? sender, EventArgs e)
    {
        if (SelectedRequest is not { } request)
        {
            ShowSelectionHint("talep");
            return;
        }

        if (request.AllowedNextStatuses.Count == 0)
        {
            MessageBox.Show(FindForm(), $"Bu talep '{request.StatusDisplay}' durumunda; kapanmış taleplerin durumu değiştirilemez.",
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var options = request.AllowedNextStatuses
            .Select(s => new OptionItem<RequestStatus>(s, s.ToDisplayName()))
            .ToList();
        using var dialog = new SelectOptionForm(
            "Talep Durumu",
            $"#{request.Id} için yeni durum (şu an: {request.StatusDisplay}):",
            options);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK || dialog.SelectedOption is not OptionItem<RequestStatus> selected)
        {
            return;
        }

        var changed = await RunSafeAsync("Talep durumu değiştirilemedi", () =>
            Runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(s => s.ChangeStatusAsync(request.Id, selected.Value)));
        if (changed)
        {
            await RefreshDataAsync();
        }
    }
}
