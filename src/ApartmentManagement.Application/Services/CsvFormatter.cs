using System.Text;

namespace ApartmentManagement.Application.Services;

/// <summary>
/// Basit CSV yardımcı sınıfı (RFC 4180 benzeri, ayırıcı ";" — Türkçe Excel uyumlu): her alan çift tırnak içine alınır, içteki tırnaklar ikilenir.
/// Böylece virgül, tırnak ve satır sonu içeren açıklamalar da sütunları bozmaz.
/// </summary>
internal static class CsvFormatter
{
    private const char Separator = ';'; // Türkçe Excel ayırıcı olarak ';' bekler
    private const string NewLine = "\r\n";

    public static void AppendRow(StringBuilder builder, IEnumerable<string?> fields)
    {
        builder.Append(string.Join(Separator, fields.Select(Escape)));
        builder.Append(NewLine);
    }

    public static string Escape(string? value)
    {
        var text = value ?? string.Empty;

        // CSV/formül enjeksiyonu önlemi: Excel '=', '+', '-', '@' ile başlayan hücreyi formül sanabilir.
        if (text.Length > 0 && text[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            text = "'" + text;
        }

        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
