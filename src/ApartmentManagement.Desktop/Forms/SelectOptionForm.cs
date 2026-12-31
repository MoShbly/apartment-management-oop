using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Forms;

/// <summary>
/// Genel amaçlı "listeden seç" penceresi (daire durumu, talep durumu...).
/// Seçenekler çağıran tarafından verilir; örn. talep için yalnızca DTO.AllowedNextStatuses gösterilir.
/// </summary>
public partial class SelectOptionForm : DesktopForm
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public SelectOptionForm()
    {
        InitializeComponent();
        ApplyDialogLayout();
    }

    public SelectOptionForm(string title, string prompt, IEnumerable<object> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        InitializeComponent();
        ApplyDialogLayout();
        Text = title;
        lblPrompt.Text = prompt;
        cmbOptions.SetRawOptions(options);
        cmbOptions.SelectRawIndex(cmbOptions.OptionCount > 0 ? 0 : -1);
    }

    /// <summary>Kullanıcının seçtiği öğe (Tamam'a basıldıysa).</summary>
    public object? SelectedOption => DialogResult == DialogResult.OK ? cmbOptions.SelectedOption : null;

    private void ApplyDialogLayout()
    {
        var body = DialogLayout.Create(this, "Durum seçimi", new Size(500, 280), btnSave, btnCancel);
        DialogLayout.AddFullRow(body, lblPrompt);
        var caption = new Label { Text = "Yeni değer:" };
        DialogLayout.AddField(body, caption, cmbOptions);
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (cmbOptions.SelectedOption is null)
        {
            MessageBox.Show(this, "Lütfen bir seçenek seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
