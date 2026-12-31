using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Views;

/// <summary>
/// İletişim rehberi (salt okunur). Kullanılan servis: <see cref="IContactDirectoryService.SearchAsync"/>.
/// Rol sütunu polimorfik GetRoleDescription() çağrısından gelir.
/// </summary>
public partial class ContactsView : ViewBase
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ContactsView()
    {
        InitializeComponent();
        UiTheme.ApplyView(this);
    }

    public ContactsView(ServiceRunner runner)
        : base(runner)
    {
        InitializeComponent();
        UiTheme.ApplyView(this);
        GridStyler.Apply(gridContacts);
    }

    public override Task RefreshDataAsync() => RunSafeAsync("Rehber yüklenemedi", async () =>
    {
        var term = txtSearch.Text;
        var contacts = await Runner.RunAsync<IContactDirectoryService, IReadOnlyList<PersonDto>>(s => s.SearchAsync(term));
        gridContacts.DataSource = contacts.ToList();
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
}
