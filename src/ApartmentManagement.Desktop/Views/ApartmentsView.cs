using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Desktop.Forms;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Desktop.Views;

/// <summary>
/// Daire listesi ve CRUD. Kullanılan servis: <see cref="IApartmentService"/>
/// (SearchAsync, CreateAsync/UpdateAsync [ApartmentEditForm içinde], DeleteAsync, ChangeStatusAsync).
/// </summary>
public partial class ApartmentsView : ViewBase
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ApartmentsView()
    {
        InitializeComponent();
    }

    public ApartmentsView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
        GridStyler.Apply(gridApartments);
    }

    private ApartmentDto? SelectedApartment => gridApartments.GetSelected<ApartmentDto>();

    public override Task RefreshDataAsync() => RunSafeAsync("Daireler yüklenemedi", async () =>
    {
        var term = txtSearch.Text;
        var apartments = await Runner.RunAsync<IApartmentService, IReadOnlyList<ApartmentDto>>(s => s.SearchAsync(term));
        gridApartments.DataSource = apartments.ToList();
    });

    private async void btnSearch_Click(object? sender, EventArgs e) => await RefreshDataAsync();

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
        using var dialog = new ApartmentEditForm(Runner, existing: null);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnEdit_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void gridApartments_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await EditSelectedAsync();
        }
    }

    private async Task EditSelectedAsync()
    {
        if (SelectedApartment is not { } apartment)
        {
            ShowSelectionHint("daire");
            return;
        }

        using var dialog = new ApartmentEditForm(Runner, apartment);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedApartment is not { } apartment)
        {
            ShowSelectionHint("daire");
            return;
        }

        if (!Confirm($"'{apartment.ApartmentNumber}' numaralı daire silinsin mi?"))
        {
            return;
        }

        // Silme kuralları (sakin/talep varsa silinemez) serviste denetlenir; ihlalde Türkçe uyarı gösterilir.
        var deleted = await RunSafeAsync("Daire silinemedi", () =>
            Runner.RunAsync<IApartmentService>(s => s.DeleteAsync(apartment.Id)));
        if (deleted)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnChangeStatus_Click(object? sender, EventArgs e)
    {
        if (SelectedApartment is not { } apartment)
        {
            ShowSelectionHint("daire");
            return;
        }

        var options = EnumOptions.ApartmentStatuses().Where(o => o.Value != apartment.Status).ToList();
        using var dialog = new SelectOptionForm(
            "Daire Durumu",
            $"'{apartment.ApartmentNumber}' için yeni durum (şu an: {apartment.StatusDisplay}):",
            options);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK || dialog.SelectedOption is not OptionItem<ApartmentStatus> selected)
        {
            return;
        }

        var changed = await RunSafeAsync("Daire durumu değiştirilemedi", () =>
            Runner.RunAsync<IApartmentService, ApartmentDto>(s => s.ChangeStatusAsync(apartment.Id, selected.Value)));
        if (changed)
        {
            await RefreshDataAsync();
        }
    }
}
