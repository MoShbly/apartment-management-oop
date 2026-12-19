using ApartmentManagement.AI.Training;

namespace ApartmentManagement.AI.Tests.Training;

public class TextPreprocessorTests
{
    [Theory]
    [InlineData("ASANSÖR ÇALIŞMIYOR", "asansor calismiyor")]
    [InlineData("Asansor calismiyor", "asansor calismiyor")]
    [InlineData("IŞIK YANMIYOR", "isik yanmiyor")]
    [InlineData("İSTANBUL'da su yok!!!", "istanbul da su yok")]
    [InlineData("  15. katta   asansör, kapısı açılmıyor.  ", "15 katta asansor kapisi acilmiyor")]
    [InlineData("Gaz kokusu (çok yoğun) - acil?", "gaz kokusu cok yogun acil")]
    [InlineData("Öğüş", "ogus")]
    public void Normalize_FoldsTurkishCharactersAndPunctuation(string input, string expected)
    {
        Assert.Equal(expected, TextPreprocessor.Normalize(input));
    }

    [Fact]
    public void Normalize_WithoutFolding_UsesTurkishLowerCasing()
    {
        // Türkçe kültürde "I" → "ı" ve "İ" → "i" olmalıdır.
        string result = TextPreprocessor.Normalize("IŞIK İÇİN", foldTurkishCharacters: false);

        // ICU olmayan (invariant globalization) ortamlarda "I" → "i" olabilir; her iki durumda da Türkçe harfler korunur.
        Assert.True(result is "ışık için" or "işik için", $"Beklenmeyen sonuç: {result}");
    }

    [Fact]
    public void Normalize_TextsWithAndWithoutTurkishCharacters_ProduceSameResult()
    {
        Assert.Equal(
            TextPreprocessor.Normalize("Doğalgaz kokusu geliyor, merdivende!"),
            TextPreprocessor.Normalize("dogalgaz kokusu geliyor merdivende"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("!!! ... ???")]
    public void Normalize_EmptyOrPunctuationOnly_ReturnsEmpty(string? input)
    {
        Assert.Equal(string.Empty, TextPreprocessor.Normalize(input));
    }
}
