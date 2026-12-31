namespace ApartmentManagement.Desktop.Common;

/// <summary>Kaydırılabilir form içeriği, sarılan açıklamalar ve sabit eylem alanı.</summary>
internal static class DialogLayout
{
    internal static TableLayoutPanel Create(DesktopForm form, string heading, Size desiredSize, DesktopButton save, DesktopButton cancel)
    {
        form.SuspendLayout();
        form.Controls.Clear();
        form.BackColor = UiTheme.Canvas;
        form.ForeColor = UiTheme.Ink;
        form.FormBorderStyle = FormBorderStyle.Sizable;
        var screen = Screen.FromControl(form).WorkingArea;
        form.ClientSize = new Size(Math.Min(desiredSize.Width, Math.Max(360, screen.Width - 90)),
            Math.Min(desiredSize.Height, Math.Max(290, screen.Height - 100)));
        form.MinimumSize = new Size(Math.Min(470, screen.Width - 40), Math.Min(340, screen.Height - 40));

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.Canvas,
            Padding = new Padding(16),
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 61));

        var title = new Label
        {
            Text = heading,
            Font = UiTheme.Heading,
            ForeColor = UiTheme.Ink,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(4, 0, 4, 9),
        };

        var scroller = new Panel
        {
            Dock = DockStyle.Fill, AutoScroll = true,
            Padding = new Padding(10), BackColor = UiTheme.Surface,
            Margin = new Padding(0),
        };
        var body = CreateFields();
        scroller.Controls.Add(body);

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
            BackColor = UiTheme.Canvas, Padding = new Padding(0, 10, 0, 0),
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        UiTheme.StyleButton(save, true);
        UiTheme.StyleButton(cancel, false);
        save.MinimumSize = cancel.MinimumSize = new Size(110, 36);
        save.Anchor = cancel.Anchor = AnchorStyles.Right;
        save.Dock = cancel.Dock = DockStyle.None;
        footer.Controls.Add(cancel, 1, 0);
        footer.Controls.Add(save, 2, 0);

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(scroller, 0, 1);
        layout.Controls.Add(footer, 0, 2);
        form.Controls.Add(layout);
        form.AcceptButton = save;
        form.CancelButton = cancel;
        form.ResumeLayout(true);
        return body;
    }

    internal static TableLayoutPanel CreateFields()
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 0,
            GrowStyle = TableLayoutPanelGrowStyle.AddRows,
            BackColor = UiTheme.Surface,
            Padding = new Padding(5),
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        return table;
    }

    private static int Row(TableLayoutPanel table)
    {
        var row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        return row;
    }

    internal static void AddField(TableLayoutPanel table, Label caption, Control input, int minimumHeight = 0)
    {
        int row = Row(table);
        FormatLabel(table, caption, false);
        caption.Font = UiTheme.Strong;
        caption.Margin = new Padding(6, 9, 6, 7);
        table.Controls.Add(caption, 0, row);

        if (input is Label value)
        {
            FormatLabel(table, value, false, true);
        }
        else
        {
            input.Font = UiTheme.Body;
            input.ForeColor = UiTheme.Ink;
            input.BackColor = UiTheme.Surface;
            input.Dock = DockStyle.Top;
            input.Margin = new Padding(6, 5, 6, 7);
            if (minimumHeight > 0)
            {
                input.MinimumSize = new Size(0, minimumHeight);
                input.Height = minimumHeight;
            }
        }
        table.Controls.Add(input, 1, row);
    }

    internal static void AddFullRow(TableLayoutPanel table, Control control)
    {
        int row = Row(table);
        if (control is Label label)
            FormatLabel(table, label, true);
        else if (control is DesktopButton button)
        {
            UiTheme.StyleButton(button);
            button.Anchor = AnchorStyles.Right;
            button.Dock = DockStyle.None;
            button.Margin = new Padding(6, 5, 6, 10);
        }
        else
        {
            control.Dock = DockStyle.Top;
            control.Margin = new Padding(6, 6, 6, 8);
        }

        table.Controls.Add(control, 0, row);
        table.SetColumnSpan(control, 2);
    }

    private static void FormatLabel(TableLayoutPanel table, Label label, bool wholeRow, bool value = false)
    {
        UiTheme.StyleLabel(label);
        label.AutoSize = true;
        label.Dock = DockStyle.Top;
        label.Margin = new Padding(6, 7, 6, 7);

        // AutoSize ile uzun Türkçe AI açıklamaları yatay taşma yerine satır kırar.
        void Wrap()
        {
            double fraction = wholeRow ? 1 : value ? 0.68 : 0.32;
            label.MaximumSize = new Size(Math.Max(80, (int)((table.ClientSize.Width - table.Padding.Horizontal) * fraction) - 20), 0);
        }
        Wrap();
        table.SizeChanged += (_, _) => Wrap();
    }
}
