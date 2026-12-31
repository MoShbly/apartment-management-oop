using System.Globalization;

#if USE_DEVEXPRESS
using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
#endif

namespace ApartmentManagement.Desktop.Common;

/// <summary>Her iki arayüzde de DTO alanı, Türkçe başlık ve biçimi aynı kaynaktan tanımlanır.</summary>
public sealed record GridColumnSpec(string FieldName, string Caption, int Width, string? Format = null, bool IsCheckBox = false);

/// <summary>Veri tablosu bağlama ve seçim olayları. Lisanslı derlemede gerçek GridControl/GridView kullanılır.</summary>
public static class GridStyler
{
    public const string DateFormat = "dd.MM.yyyy HH:mm";

    public static void AddColumns(DesktopGrid grid, params GridColumnSpec[] specs)
    {
        ArgumentNullException.ThrowIfNull(grid);
#if USE_DEVEXPRESS
        var view = GetView(grid);
        view.OptionsBehavior.AutoPopulateColumns = false;
        for (var i = 0; i < specs.Length; i++)
        {
            var spec = specs[i];
            var column = new GridColumn
            {
                FieldName = spec.FieldName,
                Caption = spec.Caption,
                Width = Math.Max(spec.Width, TextRenderer.MeasureText(spec.Caption, UiTheme.Strong).Width + 22),
                Visible = true,
                VisibleIndex = i,
            };
            column.OptionsColumn.AllowEdit = false;
            if (spec.Format is not null)
            {
                column.DisplayFormat.FormatType = FormatType.Numeric;
                column.DisplayFormat.FormatString = spec.Format;
            }
            view.Columns.Add(column);
        }
#else
        grid.AutoGenerateColumns = false;
        foreach (var spec in specs)
        {
            DataGridViewColumn column = spec.IsCheckBox
                ? new DataGridViewCheckBoxColumn()
                : new DataGridViewTextBoxColumn();
            column.DataPropertyName = spec.FieldName;
            column.Name = spec.FieldName;
            column.HeaderText = spec.Caption;
            column.FillWeight = spec.Width;
            column.MinimumWidth = Math.Max(spec.Width, TextRenderer.MeasureText(spec.Caption, UiTheme.Small).Width + 22);
            column.ReadOnly = true;
            if (spec.Format is not null)
            {
                column.DefaultCellStyle.Format = spec.Format;
            }
            grid.Columns.Add(column);
        }
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
#endif
    }

    public static void Apply(DesktopGrid grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
#if USE_DEVEXPRESS
        var view = GetView(grid);
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.ReadOnly = true;
        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsSelection.MultiSelect = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ShowAutoFilterRow = true;
        view.OptionsFind.AlwaysVisible = true;
        view.OptionsView.ColumnAutoWidth = false;
        view.OptionsView.ShowIndicator = false;
        view.RowHeight = 34;
        view.ColumnPanelRowHeight = 40;
        view.Appearance.HeaderPanel.Font = UiTheme.Strong;
        view.Appearance.HeaderPanel.ForeColor = UiTheme.Ink;
        view.Appearance.HeaderPanel.BackColor = UiTheme.Canvas;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.Row.Font = UiTheme.Body;
        view.Appearance.Row.ForeColor = UiTheme.Ink;
        view.Appearance.Row.Options.UseFont = true;
        view.Appearance.Row.Options.UseForeColor = true;
        view.Appearance.EvenRow.BackColor = UiTheme.Canvas;
        view.Appearance.EvenRow.Options.UseBackColor = true;
        view.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is DateTime date)
            {
                e.DisplayText = LocalDate(date);
            }
        };
#else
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
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = UiTheme.Line;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = UiTheme.Strong;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(7, 0, 4, 0);
        grid.DefaultCellStyle.Font = UiTheme.Body;
        grid.DefaultCellStyle.ForeColor = UiTheme.Ink;
        grid.DefaultCellStyle.SelectionBackColor = UiTheme.SoftTeal;
        grid.DefaultCellStyle.SelectionForeColor = UiTheme.Ink;
        grid.DefaultCellStyle.Padding = new Padding(7, 0, 5, 0);
        grid.RowTemplate.Height = 36;
        grid.AlternatingRowsDefaultCellStyle.BackColor = UiTheme.Canvas;
        grid.CellFormatting += (_, e) =>
        {
            if (e.Value is DateTime date)
            {
                e.Value = LocalDate(date);
                e.FormattingApplied = true;
            }
        };
#endif
    }

    public static void OnRowActivated(DesktopGrid grid, EventHandler handler)
    {
#if USE_DEVEXPRESS
        var view = GetView(grid);
        view.RowCellClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 2 && view.IsDataRow(e.RowHandle))
                handler(grid, EventArgs.Empty);
        };
#else
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                handler(grid, EventArgs.Empty);
        };
#endif
    }

    public static void OnSelectionChanged(DesktopGrid grid, EventHandler handler)
    {
#if USE_DEVEXPRESS
        GetView(grid).FocusedRowChanged += (_, _) => handler(grid, EventArgs.Empty);
#else
        grid.SelectionChanged += handler;
#endif
    }

#if USE_DEVEXPRESS
    private static GridView GetView(DesktopGrid grid)
    {
        if (grid.MainView is GridView view)
        {
            return view;
        }

        // GridControl normalde varsayılan GridView ile oluşturulur; gerekirse açıkça bağla.
        view = new GridView(grid);
        grid.MainView = view;
        return view;
    }
#endif

    private static string LocalDate(DateTime date)
    {
        var local = date.Kind == DateTimeKind.Local ? date : DateTime.SpecifyKind(date, DateTimeKind.Utc).ToLocalTime();
        return local.ToString(DateFormat, CultureInfo.CurrentCulture);
    }

    /// <summary>Seçili satırın bağlı DTO nesnesini döndürür.</summary>
    public static T? GetSelected<T>(this DesktopGrid grid) where T : class
    {
        ArgumentNullException.ThrowIfNull(grid);
#if USE_DEVEXPRESS
        var view = GetView(grid);
        return view.IsDataRow(view.FocusedRowHandle) ? view.GetFocusedRow() as T : null;
#else
        return grid.CurrentRow?.DataBoundItem as T;
#endif
    }
}
