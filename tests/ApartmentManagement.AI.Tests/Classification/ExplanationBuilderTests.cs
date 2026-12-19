using ApartmentManagement.AI.Classification;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.AI.Tests.Classification;

public class ExplanationBuilderTests
{
    [Theory]
    [InlineData(RequestCategory.Elevator, "Asansör arızası tespit edildi. Teknik servis tarafından kontrol edilmesi önerilir.")]
    [InlineData(RequestCategory.Electrical, "Elektrik arızası tespit edildi.")]
    [InlineData(RequestCategory.Plumbing, "Su/tesisat arızası tespit edildi.")]
    [InlineData(RequestCategory.Cleaning, "Temizlik talebi tespit edildi.")]
    [InlineData(RequestCategory.Security, "Güvenlik sorunu tespit edildi.")]
    [InlineData(RequestCategory.Other, "'Diğer' kategorisinde")]
    public void Build_ContainsCategoryTemplate(RequestCategory category, string expected)
    {
        string text = ExplanationBuilder.Build(category, 0.9f, RequestPriority.Medium, 0.9f, 0.5f);

        Assert.Contains(expected, text);
    }

    [Theory]
    [InlineData(RequestPriority.High, "Önerilen öncelik: Yüksek")]
    [InlineData(RequestPriority.Medium, "Önerilen öncelik: Orta")]
    [InlineData(RequestPriority.Low, "Önerilen öncelik: Düşük")]
    public void Build_ContainsPrioritySentence(RequestPriority priority, string expected)
    {
        Assert.Contains(expected, ExplanationBuilder.Build(RequestCategory.Other, 0.9f, priority, 0.9f, 0.5f));
    }

    [Fact]
    public void Build_LowConfidence_AddsWarningWithPercentage()
    {
        string text = ExplanationBuilder.Build(RequestCategory.Cleaning, 0.42f, RequestPriority.Low, 0.9f, 0.5f);

        Assert.Contains("Model bu tahminden emin değil (%42). Lütfen kategoriyi kontrol edin.", text);
    }

    [Fact]
    public void Build_HighConfidence_HasNoWarning()
    {
        string text = ExplanationBuilder.Build(RequestCategory.Cleaning, 0.93f, RequestPriority.Low, 0.9f, 0.5f);

        Assert.DoesNotContain(ExplanationBuilder.LowConfidencePrefix, text);
        Assert.DoesNotContain("Öncelik önerisi de kesin değil", text);
        Assert.Contains("Kategori güveni: %93", text);
    }

    [Fact]
    public void Build_LowPriorityConfidence_AddsPriorityWarning()
    {
        string text = ExplanationBuilder.Build(RequestCategory.Cleaning, 0.93f, RequestPriority.Low, 0.4f, 0.5f);

        Assert.Contains("Öncelik önerisi de kesin değil (%40)", text);
    }

    [Theory]
    [InlineData(0f, "%0")]
    [InlineData(0.875f, "%88")]
    [InlineData(1f, "%100")]
    [InlineData(1.5f, "%100")]
    public void FormatPercent_FormatsTurkishStyle(float value, string expected)
    {
        Assert.Equal(expected, ExplanationBuilder.FormatPercent(value));
    }
}
