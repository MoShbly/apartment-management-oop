using System.Drawing;

namespace ApartmentManagement.Desktop.Common;

/// <summary>Uygulama genelinde ortak renkler, yazı biçimleri ve eylem hiyerarşisi.</summary>
internal static class UiTheme
{
    internal static readonly Color Navy = Color.FromArgb(19, 36, 55);
    internal static readonly Color NavHover = Color.FromArgb(37, 60, 80);
    internal static readonly Color Teal = Color.FromArgb(0, 118, 125);
    internal static readonly Color TealDark = Color.FromArgb(0, 93, 100);
    internal static readonly Color Canvas = Color.FromArgb(239, 244, 248);
    internal static readonly Color Surface = Color.White;
    internal static readonly Color Ink = Color.FromArgb(23, 40, 56);
    internal static readonly Color Muted = Color.FromArgb(74, 94, 109);
    internal static readonly Color Line = Color.FromArgb(218, 228, 235);
    internal static readonly Color SoftTeal = Color.FromArgb(222, 242, 240);
    internal static readonly Color Danger = Color.FromArgb(166, 45, 59);
    internal static readonly Color Amber = Color.FromArgb(156, 99, 20);

    internal static readonly Font Body = new("Segoe UI", 10F);
    internal static readonly Font Strong = new("Segoe UI", 10F, FontStyle.Bold);
    internal static readonly Font Small = new("Segoe UI", 9F);
    internal static readonly Font Heading = new("Segoe UI", 19F, FontStyle.Bold);
    internal static readonly Font CardValue = new("Segoe UI", 27F, FontStyle.Bold);

    internal static void ApplyView(Control view)
    {
        view.SuspendLayout();
        view.BackColor = Canvas;
        view.ForeColor = Ink;
        view.Padding = new Padding(16, 10, 16, 16);
        StyleChildren(view);
        view.ResumeLayout(true);
    }

    internal static void StyleChildren(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            // StatCard and the charts have their own internal visual design.
            if (control is Controls.StatCard || control is DesktopGrid)
                continue;

            switch (control)
            {
                case DesktopButton button:
                    StyleButton(button);
                    break;
                case Label label:
                    StyleLabel(label);
                    break;
                case FlowLayoutPanel panel:
                    if (panel.Name != "flowCards")
                    {
                        panel.BackColor = Surface;
                        panel.Padding = new Padding(8, 5, 8, 5);
                        panel.WrapContents = true;
                    }
                    StyleChildren(panel);
                    break;
                case GroupBox group:
                    group.Font = Strong;
                    group.BackColor = Surface;
                    group.ForeColor = Ink;
                    group.Padding = new Padding(10);
                    StyleChildren(group);
                    break;
                case OptionPicker option:
                    option.Font = Body;
                    option.ForeColor = Ink;
                    option.BackColor = Surface;
                    break;
                case DesktopTextEdit input:
                    input.Font = Body;
                    input.ForeColor = Ink;
                    input.BackColor = Surface;
                    break;
                case Control generic:
                    // MemoEdit derives TextEdit in the licensed mode; TextBox is its fallback.
                    if (generic is DesktopMemo || generic is NumericUpDown)
                    {
                        generic.Font = Body;
                        generic.ForeColor = Ink;
                        generic.BackColor = Surface;
                    }
                    else if (generic is Panel)
                    {
                        StyleChildren(generic);
                    }
                    break;
            }
        }
    }

    internal static void StyleLabel(Label label)
    {
        bool heading = label.Name == "lblTitle";
        label.Font = heading ? Heading : label.Font.Bold ? Strong : Body;
        if (heading)
        {
            label.ForeColor = Ink;
            label.Height = 54;
        }
        else if (label.ForeColor == Color.Firebrick)
            label.ForeColor = Danger;
        else if (label.ForeColor == Color.DimGray || label.Name.Contains("Hint") || label.Name.Contains("Updated"))
            label.ForeColor = Muted;
        else
            label.ForeColor = Ink;

        if (label.Parent is FlowLayoutPanel && label.AutoSize)
            label.Margin = new Padding(5, 11, 5, 3);
    }

    internal static void StyleButton(DesktopButton button, bool? primary = null)
    {
        bool destructive = button.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase);
        bool main = primary ?? (button.Name is "btnAdd" or "btnSave" or "btnSearch" or "btnFilter" or "btnSuggest" or "btnAcceptSuggestion" or "btnExportCsv");
        var fore = destructive ? Danger : main ? Surface : Ink;
        var back = main ? Teal : Surface;
        button.Font = Strong;
        button.Cursor = Cursors.Hand;
        button.Height = 36;
        button.Width = Math.Max(button.Width, TextRenderer.MeasureText(button.Text, Strong).Width + 26);
        button.Margin = new Padding(4, 4, 4, 4);
#if USE_DEVEXPRESS
        button.Appearance.Font = Strong;
        button.Appearance.ForeColor = fore;
        button.Appearance.BackColor = back;
        button.Appearance.Options.UseFont = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseBackColor = true;
#else
        button.UseVisualStyleBackColor = false;
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = back;
        button.ForeColor = fore;
        button.FlatAppearance.BorderSize = main ? 0 : 1;
        button.FlatAppearance.BorderColor = destructive ? Danger : Line;
        button.FlatAppearance.MouseOverBackColor = main ? TealDark : Canvas;
        button.FlatAppearance.MouseDownBackColor = main ? TealDark : SoftTeal;
#endif
    }
}
