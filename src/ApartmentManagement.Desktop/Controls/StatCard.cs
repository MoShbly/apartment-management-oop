using System.ComponentModel;
using System.Globalization;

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
            lblValue.ForeColor = value;
        }
    }

    public void SetValue(int value) => lblValue.Text = value.ToString("N0", CultureInfo.CurrentCulture);
}
