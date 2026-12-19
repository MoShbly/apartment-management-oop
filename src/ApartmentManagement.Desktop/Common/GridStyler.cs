using System.Globalization;

namespace ApartmentManagement.Desktop.Common;

/// <summary>
/// Tüm DataGridView'lere aynı davranışı verir: salt okunur, tam satır seçimi, otomatik sütun yok
/// (sütunlar Designer'da DataPropertyName ile tanımlı), UTC tarihleri yerel saate çevirerek gösterme.
/// DevExpress'e geçilirse yalnızca bu sınıf ve Designer dosyaları değişir.
/// </summary>
public static class GridStyler
{
    public const string DateFormat = "dd.MM.yyyy HH:mm";

    public static void Apply(DataGridView grid)
    {
        ArgumentNullException.ThrowIfNull(grid);

        grid.AutoGenerateColumns = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.BorderStyle = BorderStyle.None;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        grid.CellFormatting += FormatUtcDates;
    }

    /// <summary>Veritabanında UTC saklanan tarihleri kullanıcının yerel saatine çevirir.</summary>
    private static void FormatUtcDates(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is DateTime date)
        {
            var local = date.Kind == DateTimeKind.Local ? date : DateTime.SpecifyKind(date, DateTimeKind.Utc).ToLocalTime();
            e.Value = local.ToString(DateFormat, CultureInfo.CurrentCulture);
            e.FormattingApplied = true;
        }
    }

    /// <summary>Seçili satırın bağlı nesnesini (DTO) döndürür.</summary>
    public static T? GetSelected<T>(this DataGridView grid)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(grid);
        return grid.CurrentRow?.DataBoundItem as T;
    }
}
