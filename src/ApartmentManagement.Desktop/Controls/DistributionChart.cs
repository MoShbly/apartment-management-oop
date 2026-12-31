using System.Globalization;
using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Controls;

/// <summary>Standart WinForms modunda gerçek rapor satırlarını gösteren çubuk grafik.</summary>
internal sealed class DistributionChart : Control
{
    private IReadOnlyList<ReportRowDto> _rows = [];

    internal DistributionChart(string title)
    {
        Text = title;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = UiTheme.Surface;
        ForeColor = UiTheme.Ink;
        AccessibleName = title;
        Size = new Size(425, 310);
    }

    internal void SetRows(IEnumerable<ReportRowDto> rows)
    {
        _rows = rows.ToArray();
        Invalidate();
    }

    internal int RecommendedHeight => Math.Max(290, 60 + _rows.Count * 28);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 80 || Height < 80) return;
        var bounds = ClientRectangle;
        using var edge = new Pen(UiTheme.Line);
        using var track = new SolidBrush(UiTheme.Canvas);
        using var fill = new SolidBrush(UiTheme.Teal);
        e.Graphics.DrawRectangle(edge, 0, 0, bounds.Width - 1, bounds.Height - 1);
        TextRenderer.DrawText(e.Graphics, Text, UiTheme.Strong, new Rectangle(16, 12, Width - 32, 27), UiTheme.Ink,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        if (_rows.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "Henüz veri yok.", UiTheme.Body, new Rectangle(16, 48, Width - 32, 30), UiTheme.Muted);
            return;
        }

        int labelWidth = Math.Clamp(Width * 43 / 100, 90, 190);
        int trackX = 16 + labelWidth;
        int trackWidth = Math.Max(5, Width - trackX - 60);
        int maximum = Math.Max(1, _rows.Max(r => r.Count));
        int rowHeight = Math.Max(22, Math.Min(28, (Height - 52) / _rows.Count));
        for (int i = 0; i < _rows.Count && 47 + (i + 1) * rowHeight <= Height; i++)
        {
            var row = _rows[i];
            var y = 44 + i * rowHeight;
            var bar = new Rectangle(trackX, y + 7, trackWidth, 13);
            TextRenderer.DrawText(e.Graphics, row.Label, UiTheme.Small,
                new Rectangle(16, y, labelWidth - 8, rowHeight), UiTheme.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.Graphics.FillRectangle(track, bar);
            int width = (int)Math.Round(trackWidth * (double)row.Count / maximum);
            if (width > 0)
                e.Graphics.FillRectangle(fill, new Rectangle(bar.X, bar.Y, width, bar.Height));
            TextRenderer.DrawText(e.Graphics, row.Count.ToString("N0", CultureInfo.CurrentCulture), UiTheme.Strong,
                new Rectangle(Width - 58, y, 44, rowHeight), UiTheme.Ink,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
