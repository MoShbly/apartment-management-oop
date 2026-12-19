using System.Globalization;

namespace ApartmentManagement.DemoConsole;

/// <summary>Konsola düzenli (tablo, başlık, renkli uyarı) çıktı yazan küçük yardımcı sınıf.</summary>
public static class ConsoleOutput
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    public static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine(text);
        Console.WriteLine(new string('=', Math.Min(text.Length, 80)));
    }

    public static void Section(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"--- {text} ---");
    }

    public static void Info(string text) => Console.WriteLine(text);

    public static void Success(string text) => WriteColored("✔ " + text, ConsoleColor.Green);

    public static void Warning(string text) => WriteColored("⚠ " + text, ConsoleColor.Yellow);

    public static void Error(string text)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine("✖ " + text);
        Console.ForegroundColor = previous;
    }

    /// <summary>Yüzde biçimi: 0.873 → "%87,3".</summary>
    public static string Percent(double ratio) => "%" + (ratio * 100).ToString("0.0", Turkish);

    /// <summary>UTC tarihi yerel saate çevirip gösterir.</summary>
    public static string Date(DateTime utc) => utc.ToLocalTime().ToString("dd.MM.yyyy HH:mm", Turkish);

    /// <summary>Basit metin tablosu: sütun genişlikleri içeriğe göre hesaplanır.</summary>
    public static void Table(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
    {
        var data = rows.ToList();
        var widths = headers.Select(h => h.Length).ToArray();
        foreach (var row in data)
        {
            for (var i = 0; i < widths.Length && i < row.Count; i++)
            {
                widths[i] = Math.Max(widths[i], row[i].Length);
            }
        }

        string Format(IReadOnlyList<string> cells) =>
            string.Join(" | ", cells.Select((cell, i) => cell.PadRight(widths[i])));

        Console.WriteLine(Format(headers));
        Console.WriteLine(string.Join("-+-", widths.Select(w => new string('-', w))));
        foreach (var row in data)
        {
            Console.WriteLine(Format(row));
        }

        if (data.Count == 0)
        {
            Console.WriteLine("(kayıt yok)");
        }
    }

    private static void WriteColored(string text, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
