namespace ApartmentManagement.DemoConsole;

/// <summary>Kullanım hatası (eksik/yanlış argüman). Çıkış kodu 2 ile sonuçlanır.</summary>
public sealed class UsageException : Exception
{
    public UsageException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Komut satırı argümanlarının ayrıştırılmış hâli.
/// Genel seçenekler (--db, --models) komuttan önce veya sonra yazılabilir.
/// </summary>
public sealed class ConsoleOptions
{
    private readonly Dictionary<string, string> _named;

    private ConsoleOptions(string command, IReadOnlyList<string> positional, Dictionary<string, string> named)
    {
        Command = command;
        Positional = positional;
        _named = named;
    }

    /// <summary>Komut adı (küçük harfe çevrilmiş). Argüman yoksa "help".</summary>
    public string Command { get; }

    /// <summary>Komuttan sonraki konumsal argümanlar (örn. classify "metin").</summary>
    public IReadOnlyList<string> Positional { get; }

    /// <summary>--db ile verilen SQLite dosya yolu (yoksa null).</summary>
    public string? DatabasePath => GetOption("db");

    /// <summary>--models ile verilen ML model klasörü (yoksa null).</summary>
    public string? ModelDirectory => GetOption("models");

    public string? GetOption(string name) => _named.TryGetValue(name, out var value) ? value : null;

    /// <summary>"--isim değer" çiftlerini ve konumsal argümanları ayırır.</summary>
    public static ConsoleOptions Parse(IReadOnlyList<string> args)
    {
        var positional = new List<string>();
        var named = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            if (arg is "-h" or "--help")
            {
                positional.Insert(0, "help");
                continue;
            }

            if (arg.StartsWith("--", StringComparison.Ordinal) && arg.Length > 2)
            {
                var name = arg[2..];
                if (i + 1 >= args.Count || args[i + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    throw new UsageException($"'--{name}' seçeneği için bir değer girilmelidir.");
                }

                named[name] = args[++i];
                continue;
            }

            positional.Add(arg);
        }

        var command = positional.Count == 0 ? "help" : positional[0].ToLowerInvariant();
        var rest = positional.Skip(1).ToList();
        return new ConsoleOptions(command, rest, named);
    }
}
