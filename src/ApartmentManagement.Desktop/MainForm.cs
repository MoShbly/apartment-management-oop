using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Desktop.Views;

#if USE_DEVEXPRESS
using DevExpress.XtraBars.Navigation;
#endif

namespace ApartmentManagement.Desktop;

/// <summary>
/// Ana pencere: solda gezinme menüsü, sağda seçilen ekran (UserControl).
/// Ekranlar ilk açıldıklarında oluşturulur ve önbellekte tutulur; her gösterimde verileri yenilenir.
/// </summary>
public partial class MainForm : DesktopForm
{
#if !USE_DEVEXPRESS
    private static readonly Color NavBackColor = UiTheme.Navy;
    private static readonly Color NavActiveColor = UiTheme.Teal;
#endif

    private readonly Dictionary<Button, Func<ViewBase>> _viewFactories;
    private readonly Dictionary<Button, ViewBase> _views = [];

#if USE_DEVEXPRESS
    private AccordionControl? _navigation;
    private readonly Dictionary<Button, AccordionControlElement> _navigationElements = [];
#endif

    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public MainForm()
    {
        InitializeComponent();
        ApplyUiModeTitle();
        ApplyShellTheme();
        _viewFactories = [];
    }

    public MainForm(ServiceRunner runner, string databasePath)
    {
        InitializeComponent();
        ApplyUiModeTitle();
        ApplyShellTheme();
        lblStatus.Text = "Veritabanı: SQLite";
        lblStatus.ToolTipText = databasePath;
        statusStrip.ShowItemToolTips = true;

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
#if USE_DEVEXPRESS
        InitializeDevExpressNavigation();
#endif
    }

    private void ApplyShellTheme()
    {
        BackColor = UiTheme.Canvas;
        panelNav.BackColor = UiTheme.Navy;
        panelContent.BackColor = UiTheme.Canvas;
        lblAppTitle.ForeColor = Color.White;
        statusStrip.BackColor = UiTheme.Surface;
        lblStatus.ForeColor = UiTheme.Muted;
        statusStrip.Font = UiTheme.Small;

        foreach (var button in new[] { btnDashboard, btnApartments, btnResidents, btnRequests, btnReports, btnContacts })
        {
            button.Cursor = Cursors.Hand;
            button.Font = UiTheme.Strong;
            button.BackColor = UiTheme.Navy;
            button.FlatAppearance.MouseOverBackColor = UiTheme.NavHover;
            button.FlatAppearance.MouseDownBackColor = UiTheme.TealDark;
        }
    }

    private void ApplyUiModeTitle()
    {
#if USE_DEVEXPRESS
        Text += " — DevExpress";
#else
        Text += " — Standart WinForms (DevExpress etkin değil)";
#endif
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

#if USE_DEVEXPRESS
    private void InitializeDevExpressNavigation()
    {
        _navigation = new AccordionControl
        {
            Dock = DockStyle.Fill,
            AllowItemSelection = true,
            Font = UiTheme.Body,
        };
        foreach (var button in _viewFactories.Keys)
        {
            // Mevcut menü düğmeleri fallback içindir; lisanslı arayüzde AccordionControl görüntülenir.
            button.Visible = false;
            var element = new AccordionControlElement { Text = button.Text, Style = ElementStyle.Item };
            element.Click += async (_, _) => await ShowViewAsync(button);
            _navigation.Elements.Add(element);
            _navigationElements[button] = element;
        }

        panelNav.Controls.Add(_navigation);
        _navigation.BringToFront();
        lblAppTitle.SendToBack();
    }
#endif

    private void HighlightNavigation(Button active)
    {
#if USE_DEVEXPRESS
        if (_navigation is not null && _navigationElements.TryGetValue(active, out var selected))
        {
            _navigation.SelectedElement = selected;
        }
#else
        foreach (var button in _viewFactories.Keys)
        {
            button.BackColor = button == active ? NavActiveColor : NavBackColor;
        }
#endif
    }
}
