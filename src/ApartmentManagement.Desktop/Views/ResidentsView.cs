using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Desktop.Forms;

namespace ApartmentManagement.Desktop.Views;

/// <summary>
/// Sakin listesi ve CRUD. Kullanılan servis: <see cref="IResidentService"/>
/// (SearchAsync, CreateAsync/UpdateAsync [ResidentEditForm içinde], DeleteAsync).
/// </summary>
public partial class ResidentsView : ViewBase
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ResidentsView()
    {
        InitializeComponent();
    }

    public ResidentsView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
        GridStyler.Apply(gridResidents);
    }

    private ResidentDto? SelectedResident => gridResidents.GetSelected<ResidentDto>();

    public override Task RefreshDataAsync() => RunSafeAsync("Sakinler yüklenemedi", async () =>
    {
        var term = txtSearch.Text;
        var residents = await Runner.RunAsync<IResidentService, IReadOnlyList<ResidentDto>>(s => s.SearchAsync(term));
        gridResidents.DataSource = residents.ToList();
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
        using var dialog = new ResidentEditForm(Runner, existing: null);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnEdit_Click(object? sender, EventArgs e) => await EditSelectedAsync();

    private async void gridResidents_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await EditSelectedAsync();
        }
    }

    private async Task EditSelectedAsync()
    {
        if (SelectedResident is not { } resident)
        {
            ShowSelectionHint("sakin");
            return;
        }

        using var dialog = new ResidentEditForm(Runner, resident);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshDataAsync();
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedResident is not { } resident)
        {
            ShowSelectionHint("sakin");
            return;
        }

        if (!Confirm($"{resident.FullName} adlı sakin silinsin mi?"))
        {
            return;
        }

        var deleted = await RunSafeAsync("Sakin silinemedi", () =>
            Runner.RunAsync<IResidentService>(s => s.DeleteAsync(resident.Id)));
        if (deleted)
        {
            await RefreshDataAsync();
        }
    }
}
