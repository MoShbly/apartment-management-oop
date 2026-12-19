using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Desktop.Views;

namespace ApartmentManagement.Desktop;

/// <summary>
/// Ana pencere: solda gezinme menüsü, sağda seçilen ekran (UserControl).
/// Ekranlar ilk açıldıklarında oluşturulur ve önbellekte tutulur; her gösterimde verileri yenilenir.
/// </summary>
public partial class MainForm : Form
{
    private static readonly Color NavBackColor = Color.FromArgb(37, 47, 63);
    private static readonly Color NavActiveColor = Color.FromArgb(52, 101, 164);

    private readonly Dictionary<Button, Func<ViewBase>> _viewFactories;
    private readonly Dictionary<Button, ViewBase> _views = [];

    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public MainForm()
    {
        InitializeComponent();
        _viewFactories = [];
    }

    public MainForm(ServiceRunner runner, string databasePath)
    {
        InitializeComponent();
        lblStatus.Text = $"Veritabanı: {databasePath}";

        // Her menü butonu bir ekran "fabrikası" ile eşlenir (ekran ancak ilk tıklamada oluşturulur).
        _viewFactories = new Dictionary<Button, Func<ViewBase>>
        {
            [btnDashboard] = () => new DashboardView(runner),
            [btnApartments] = () => new ApartmentsView(runner),
            [btnResidents] = () => new ResidentsView(runner),
            [btnRequests] = () => new MaintenanceRequestsView(runner),
            [btnReports] = () => new ReportsView(runner),
            [btnContacts] = () => new ContactsView(runner)
        };
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_viewFactories.Count > 0)
        {
            await ShowViewAsync(btnDashboard);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        // Ekranda olmayan (önbellekteki) ekranlar Controls koleksiyonunda değildir; elle serbest bırakılır.
        foreach (var view in _views.Values.Where(v => !panelContent.Controls.Contains(v)))
        {
            view.Dispose();
        }

        base.OnFormClosed(e);
    }

    private async void NavigationButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            await ShowViewAsync(button);
        }
    }

    private async Task ShowViewAsync(Button button)
    {
        if (!_viewFactories.TryGetValue(button, out var factory))
        {
            return;
        }

        try
        {
            if (!_views.TryGetValue(button, out var view))
            {
                view = factory();
                _views[button] = view;
            }

            panelContent.SuspendLayout();
            panelContent.Controls.Clear();
            panelContent.Controls.Add(view);
            panelContent.ResumeLayout();
            HighlightNavigation(button);

            // Polimorfizm: hangi ekran olursa olsun aynı sanal metot çağrılır.
            await view.RefreshDataAsync();
        }
        catch (Exception ex)
        {
            UiErrorHandler.Show(this, ex, $"Ekran açılamadı: {button.Text}");
        }
    }

    private void HighlightNavigation(Button active)
    {
        foreach (var button in _viewFactories.Keys)
        {
            button.BackColor = button == active ? NavActiveColor : NavBackColor;
        }
    }
}
