using ApartmentManagement.AI.Models;
using ApartmentManagement.AI.Training;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.AI.Tests.Training;

public class DatasetLoaderTests
{
    private static readonly IReadOnlyList<LabeledRequest> Samples = DatasetLoader.LoadEmbedded();

    [Fact]
    public void LoadEmbedded_HasAtLeast240Rows()
    {
        Assert.True(Samples.Count >= 240, $"Örnek sayısı: {Samples.Count}");
    }

    [Fact]
    public void LoadEmbedded_EveryCategoryPresentAndRoughlyBalanced()
    {
        Dictionary<RequestCategory, int> counts = Samples.GroupBy(s => s.Category).ToDictionary(g => g.Key, g => g.Count());

        foreach (RequestCategory category in Enum.GetValues<RequestCategory>())
        {
            Assert.True(counts.TryGetValue(category, out int count), $"{category} veri setinde yok.");
            Assert.InRange(count, 35, 60);
        }
    }

    [Fact]
    public void LoadEmbedded_EveryPriorityPresent()
    {
        HashSet<RequestPriority> priorities = Samples.Select(s => s.Priority).ToHashSet();
        Assert.Equal(Enum.GetValues<RequestPriority>().Length, priorities.Count);
    }

    [Fact]
    public void LoadEmbedded_AllLabelsAreDefinedAndDescriptionsNotEmpty()
    {
        Assert.All(Samples, s =>
        {
            Assert.True(Enum.IsDefined(s.Category));
            Assert.True(Enum.IsDefined(s.Priority));
            Assert.False(string.IsNullOrWhiteSpace(s.Description));
        });
    }

    [Fact]
    public void LoadEmbedded_HasNoDuplicateDescriptions()
    {
        var duplicates = Samples
            .GroupBy(s => TextPreprocessor.Normalize(s.Description))
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        Assert.Empty(duplicates);
    }

    [Fact]
    public void LoadEmbedded_QuotedDescriptionWithCommaIsParsedAsOneField()
    {
        Assert.Contains(Samples, s => s.Description == "Asansörde mahsur kaldık, acil yardım lazım");
    }

    [Fact]
    public void Parse_HandlesQuotesEscapedQuotesAndCrLf()
    {
        const string csv = "Description,Category,Priority\r\n\"Kapı, \"\"ana\"\" giriş\",Security,High\r\nMusluk damlıyor,Plumbing,Low\r\n";

        IReadOnlyList<LabeledRequest> result = DatasetLoader.Parse(csv);

        Assert.Equal(2, result.Count);
        Assert.Equal("Kapı, \"ana\" giriş", result[0].Description);
        Assert.Equal(RequestCategory.Security, result[0].Category);
        Assert.Equal(RequestPriority.Low, result[1].Priority);
    }

    [Theory]
    [InlineData("Description,Category,Priority\nMusluk damlıyor,Water,Low")]
    [InlineData("Description,Category,Priority\nMusluk damlıyor,Plumbing,Urgent")]
    [InlineData("Description,Category,Priority\nMusluk damlıyor,Plumbing")]
    [InlineData("Description,Category,Priority\n\"Kapanmayan tırnak,Plumbing,Low")]
    [InlineData("Description,Category,Priority\n ,Plumbing,Low")]
    [InlineData("Aciklama,Kategori,Oncelik\nMusluk damlıyor,Plumbing,Low")]
    [InlineData("Description,Category,Priority\n")]
    public void Parse_InvalidContent_ThrowsInvalidDataException(string csv)
    {
        Assert.Throws<InvalidDataException>(() => DatasetLoader.Parse(csv));
    }

    [Fact]
    public void DatasetFile_IsCopiedToOutputAndMatchesEmbeddedResource()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Datasets", "maintenance_requests_tr.csv");

        Assert.True(File.Exists(path), $"Dosya bulunamadı: {path}");
        Assert.Equal(DatasetLoader.ReadEmbeddedText(), File.ReadAllText(path));
        Assert.Equal(Samples.Count, DatasetLoader.LoadFromFile(path).Count);
    }

    [Fact]
    public void ComputeSha256_IsStableAndSensitiveToChanges()
    {
        Assert.Equal(DatasetLoader.ComputeSha256("abc"), DatasetLoader.ComputeSha256("abc"));
        Assert.NotEqual(DatasetLoader.ComputeSha256("abc"), DatasetLoader.ComputeSha256("abd"));
    }
}
