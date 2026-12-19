using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Domain.Tests.Enums;

public class EnumTests
{
    [Fact]
    public void EnumValues_AreFrozen()
    {
        // Diğer katmanlar (veritabanı, AI veri seti) bu isim ve sayılara güvenir.
        Assert.Equal(
            ["Elevator", "Electrical", "Plumbing", "Cleaning", "Security", "Other"],
            Enum.GetNames<RequestCategory>());
        Assert.Equal(["Low", "Medium", "High"], Enum.GetNames<RequestPriority>());
        Assert.Equal(["Pending", "InProgress", "Completed", "Cancelled"], Enum.GetNames<RequestStatus>());
        Assert.Equal(["Vacant", "Occupied", "UnderMaintenance"], Enum.GetNames<ApartmentStatus>());
        Assert.Equal(0, (int)RequestCategory.Elevator);
        Assert.Equal(5, (int)RequestCategory.Other);
    }

    [Theory]
    [InlineData(RequestCategory.Elevator, "Asansör")]
    [InlineData(RequestCategory.Plumbing, "Su Tesisatı")]
    [InlineData(RequestCategory.Other, "Diğer")]
    public void RequestCategory_ToDisplayName_ReturnsTurkish(RequestCategory category, string expected)
    {
        Assert.Equal(expected, category.ToDisplayName());
    }

    [Fact]
    public void AllEnumValues_HaveTurkishDisplayNames()
    {
        Assert.All(Enum.GetValues<RequestCategory>(), v => Assert.NotEqual(v.ToString(), v.ToDisplayName()));
        Assert.All(Enum.GetValues<RequestPriority>(), v => Assert.NotEqual(v.ToString(), v.ToDisplayName()));
        Assert.All(Enum.GetValues<RequestStatus>(), v => Assert.NotEqual(v.ToString(), v.ToDisplayName()));
        Assert.All(Enum.GetValues<ApartmentStatus>(), v => Assert.NotEqual(v.ToString(), v.ToDisplayName()));
    }
}
