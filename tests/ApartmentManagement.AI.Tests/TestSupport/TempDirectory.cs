namespace ApartmentManagement.AI.Tests.TestSupport;

/// <summary>
/// Test başına geçici klasör: testler kullanıcının gerçek model klasörüne (LocalApplicationData) asla dokunmaz.
/// Dispose edildiğinde klasör silinir.
/// </summary>
public sealed class TempDirectory : IDisposable
{
    public TempDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ApartmentManagement.AI.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    /// <summary>Bu klasörün içeriğini yeni bir geçici klasöre kopyalar (kaydedilmiş modelleri farklı senaryolarda denemek için).</summary>
    public TempDirectory CopyToNew()
    {
        var copy = new TempDirectory();
        foreach (string file in Directory.GetFiles(Path))
        {
            File.Copy(file, System.IO.Path.Combine(copy.Path, System.IO.Path.GetFileName(file)));
        }

        return copy;
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
        catch (IOException)
        {
            // Temizlik en iyi çaba ile yapılır; geçici klasör işletim sistemi tarafından da temizlenir.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
