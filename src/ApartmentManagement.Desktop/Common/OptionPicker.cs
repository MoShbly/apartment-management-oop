#if USE_DEVEXPRESS
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
#endif

namespace ApartmentManagement.Desktop.Common;

/// <summary>Seçeneklerin gerçek değerlerini koruyan arayüz seçici. Lisanslı derlemede LookUpEdit kullanılır.</summary>
#if USE_DEVEXPRESS
public sealed class OptionPicker : LookUpEdit
{
    // Benzersiz sıra anahtarı, null değerli "Tümü" seçeneğinin de normal bir seçenek olmasını sağlar.
    public sealed record LookupRow(int Key, string DisplayText, object Item);
    private List<LookupRow> _rows = [];

    public OptionPicker()
    {
        Properties.ValueMember = nameof(LookupRow.Key);
        Properties.DisplayMember = nameof(LookupRow.DisplayText);
        Properties.NullText = string.Empty;
        Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        Properties.ShowHeader = false;
        Properties.ShowFooter = false;
        Properties.Columns.Add(new LookUpColumnInfo(nameof(LookupRow.DisplayText)));
        EditValueChanged += (_, _) => OptionChanged?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? OptionChanged;
    public int OptionCount => _rows.Count;
    public object? SelectedOption => EditValue is int index && index >= 0 && index < _rows.Count
        ? _rows[index].Item
        : null;
    public void SetRawOptions(IEnumerable<object> options)
    {
        _rows = options.Select((item, index) => new LookupRow(index, item.ToString() ?? string.Empty, item)).ToList();
        EditValue = null;
        Properties.DataSource = _rows;
    }
    public object GetRawOption(int index) => _rows[index].Item;
    public void SelectRawIndex(int index) => EditValue = index >= 0 && index < _rows.Count ? index : null;
}
#else
public sealed class OptionPicker : ComboBox
{
    public event EventHandler? OptionChanged
    {
        add => SelectedIndexChanged += value;
        remove => SelectedIndexChanged -= value;
    }

    public int OptionCount => Items.Count;
    public object? SelectedOption => SelectedItem;

    public void SetRawOptions(IEnumerable<object> options)
    {
        BeginUpdate();
        try
        {
            Items.Clear();
            Items.AddRange(options.ToArray());
        }
        finally
        {
            EndUpdate();
        }
    }

    public object GetRawOption(int index) => Items[index]!;
    public void SelectRawIndex(int index) => SelectedIndex = index;
}
#endif
