using System.ComponentModel;
using System.Globalization;
using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Controls;

/// <summary>
/// Gösterge panelindeki sayı kartı (yeniden kullanılabilir UserControl).
/// Kapsülleme: içteki Label'lar dışarıya açılmaz; yalnızca Title, AccentColor ve SetValue kullanılır.
/// </summary>
public partial class StatCard : UserControl
{
    public StatCard()
    {
        InitializeComponent();
        BorderStyle = BorderStyle.None;
        Padding = new Padding(1);
        BackColor = UiTheme.Surface;
        lblTitle.Font = UiTheme.Strong;
        lblTitle.ForeColor = UiTheme.Muted;
        lblTitle.Padding = new Padding(13, 8, 7, 0);
        lblTitle.Height = 43;
        lblValue.Font = UiTheme.CardValue;
        lblValue.ForeColor = UiTheme.Ink;
        lblValue.Padding = new Padding(13, 0, 8, 4);
        panelAccent.Width = 4;
    }

    /// <summary>Kart başlığı (örn. "Toplam Daire").</summary>
    [Category("Appearance")]
    [Description("Kartın başlık metni.")]
    [DefaultValue("Başlık")]
    public string Title
    {
        get => lblTitle.Text;
        set => lblTitle.Text = value;
    }

    /// <summary>Soldaki renk şeridi.</summary>
    [Category("Appearance")]
    [Description("Kartın vurgu rengi.")]
    [DefaultValue(typeof(Color), "SteelBlue")]
    public Color AccentColor
    {
        get => panelAccent.BackColor;
        set
        {
            panelAccent.BackColor = value;
            lblValue.ForeColor = UiTheme.Ink;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width > 1 && Height > 1)
        {
            using var pen = new Pen(UiTheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }

    public void SetValue(int value) => lblValue.Text = value.ToString("N0", CultureInfo.CurrentCulture);
}
