namespace ApartmentManagement.Desktop.Forms;

/// <summary>
/// Genel amaçlı "listeden seç" penceresi (daire durumu, talep durumu...).
/// Seçenekler çağıran tarafından verilir; örn. talep için yalnızca DTO.AllowedNextStatuses gösterilir.
/// </summary>
public partial class SelectOptionForm : Form
{
    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public SelectOptionForm()
    {
        InitializeComponent();
    }

    public SelectOptionForm(string title, string prompt, IEnumerable<object> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        InitializeComponent();
        Text = title;
        lblPrompt.Text = prompt;
        cmbOptions.Items.AddRange(options.ToArray());
        if (cmbOptions.Items.Count > 0)
        {
            cmbOptions.SelectedIndex = 0;
        }
    }

    /// <summary>Kullanıcının seçtiği öğe (Tamam'a basıldıysa).</summary>
    public object? SelectedOption => DialogResult == DialogResult.OK ? cmbOptions.SelectedItem : null;

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (cmbOptions.SelectedItem is null)
        {
            MessageBox.Show(this, "Lütfen bir seçenek seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
