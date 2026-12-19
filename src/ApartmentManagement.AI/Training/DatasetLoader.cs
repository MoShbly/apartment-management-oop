using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using ApartmentManagement.AI.Models;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.AI.Training;

/// <summary>
/// Etiketli Türkçe veri setini (CSV) okur ve doğrular.
/// Biçim: başlık satırı <c>Description,Category,Priority</c>; virgül içeren açıklamalar çift tırnak içinde yazılır.
/// Varsayılan kaynak DLL içine gömülü (EmbeddedResource) dosyadır; böylece program hangi klasörden
/// çalıştırılırsa çalıştırılsın veri seti bulunur.
/// </summary>
public static class DatasetLoader
{
    /// <summary>Gömülü kaynağın adı (csproj içindeki LogicalName ile aynı olmalıdır).</summary>
    public const string EmbeddedResourceName = "ApartmentManagement.AI.Datasets.maintenance_requests_tr.csv";

    private const string ExpectedHeader = "Description,Category,Priority";

    /// <summary>Gömülü veri setinin ham metnini döndürür.</summary>
    public static string ReadEmbeddedText()
    {
        Assembly assembly = typeof(DatasetLoader).Assembly;
        using Stream? stream = assembly.GetManifestResourceStream(EmbeddedResourceName)
            ?? throw new InvalidOperationException($"Gömülü veri seti bulunamadı: {EmbeddedResourceName}");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    /// <summary>Ayarlara göre veri setinin ham metnini okur: <see cref="AiOptions.DatasetPath"/> boşsa gömülü dosya.</summary>
    public static string ReadText(AiOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return string.IsNullOrWhiteSpace(options.DatasetPath)
            ? ReadEmbeddedText()
            : File.ReadAllText(options.DatasetPath, Encoding.UTF8);
    }

    /// <summary>Gömülü veri setini okuyup ayrıştırır.</summary>
    public static IReadOnlyList<LabeledRequest> LoadEmbedded() => Parse(ReadEmbeddedText());

    /// <summary>Bir CSV dosyasını okuyup ayrıştırır.</summary>
    public static IReadOnlyList<LabeledRequest> LoadFromFile(string path) => Parse(File.ReadAllText(path, Encoding.UTF8));

    /// <summary>
    /// CSV metnini etiketli örneklere çevirir. Her satır doğrulanır: 3 alan olmalı, açıklama boş olmamalı,
    /// kategori ve öncelik enum adlarından biri olmalı. Hatalı satırda satır numarasıyla birlikte hata fırlatılır.
    /// </summary>
    /// <exception cref="InvalidDataException">Biçim veya etiket hatası.</exception>
    public static IReadOnlyList<LabeledRequest> Parse(string csvText)
    {
        ArgumentNullException.ThrowIfNull(csvText);

        string[] lines = csvText.TrimStart('\uFEFF').Split('\n');
        if (lines.Length == 0 || lines[0].Trim() != ExpectedHeader)
        {
            throw new InvalidDataException($"Veri seti başlığı '{ExpectedHeader}' olmalıdır.");
        }

        var samples = new List<LabeledRequest>();
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(line))
            {
                continue; // boş satırları (ör. dosya sonundaki) atla
            }

            int lineNumber = i + 1;
            IReadOnlyList<string> fields = SplitCsvLine(line, lineNumber);
            if (fields.Count != 3)
            {
                throw new InvalidDataException($"Satır {lineNumber}: 3 alan bekleniyordu, {fields.Count} bulundu.");
            }

            string description = fields[0].Trim();
            if (description.Length == 0)
            {
                throw new InvalidDataException($"Satır {lineNumber}: açıklama boş olamaz.");
            }

            // ignoreCase: false → veri setindeki etiketler enum adlarıyla birebir aynı olmalı.
            if (!Enum.TryParse(fields[1].Trim(), ignoreCase: false, out RequestCategory category)
                || !Enum.IsDefined(category))
            {
                throw new InvalidDataException($"Satır {lineNumber}: geçersiz kategori '{fields[1]}'.");
            }

            if (!Enum.TryParse(fields[2].Trim(), ignoreCase: false, out RequestPriority priority)
                || !Enum.IsDefined(priority))
            {
                throw new InvalidDataException($"Satır {lineNumber}: geçersiz öncelik '{fields[2]}'.");
            }

            samples.Add(new LabeledRequest(description, category, priority));
        }

        if (samples.Count == 0)
        {
            throw new InvalidDataException("Veri seti hiç örnek içermiyor.");
        }

        return samples;
    }

    /// <summary>Veri setinin SHA-256 özetini (hex) hesaplar; model dosyalarının güncel olup olmadığını anlamak için.</summary>
    public static string ComputeSha256(string text)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        return Convert.ToHexString(hash);
    }

    /// <summary>
    /// Tek bir CSV satırını alanlara böler (RFC 4180'in basit hâli):
    /// tırnak içindeki virgüller ayırıcı sayılmaz, tırnak içinde "" bir tırnak karakteri demektir.
    /// </summary>
    internal static IReadOnlyList<string> SplitCsvLine(string line, int lineNumber)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++; // kaçışlı tırnak ("")
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        if (inQuotes)
        {
            throw new InvalidDataException($"Satır {lineNumber}: kapanmamış çift tırnak.");
        }

        fields.Add(current.ToString());
        return fields;
    }
}
