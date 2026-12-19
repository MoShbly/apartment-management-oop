using ApartmentManagement.Domain.Exceptions;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Domain.Tests.ValueObjects;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("05321234567", "05321234567")]
    [InlineData("0532 123 45 67", "05321234567")]
    [InlineData("0532-123-45-67", "05321234567")]
    [InlineData("(0532) 123 45 67", "05321234567")]
    [InlineData("+90 532 123 45 67", "05321234567")]
    [InlineData("+90 (532) 123-45-67", "05321234567")]
    [InlineData("905321234567", "05321234567")]
    [InlineData("0090 532 123 45 67", "05321234567")]
    [InlineData("5321234567", "05321234567")]
    [InlineData("  0532.123.45.67  ", "05321234567")]
    [InlineData("0212 555 66 77", "02125556677")]
    [InlineData("0850 222 33 44", "08502223344")]
    public void Create_WithValidInput_Normalizes(string input, string expected)
    {
        var phone = PhoneNumber.Create(input);

        Assert.Equal(expected, phone.Value);
        Assert.Equal(expected, phone.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("0532 123 45")]
    [InlineData("053212345678")]
    [InlineData("0132 123 45 67")]
    [InlineData("0532 123 45 6a")]
    [InlineData("0532/123/45/67")]
    [InlineData("++905321234567")]
    [InlineData("0532+1234567")]
    public void Create_WithInvalidInput_ThrowsWithTurkishMessage(string? input)
    {
        var ex = Assert.Throws<DomainValidationException>(() => PhoneNumber.Create(input));

        Assert.Equal(nameof(PhoneNumber), ex.FieldName);
        Assert.StartsWith("Geçerli bir telefon numarası giriniz", ex.Message);
    }

    [Fact]
    public void TryCreate_ReturnsResultWithoutThrowing()
    {
        Assert.True(PhoneNumber.TryCreate("0532 123 45 67", out var valid));
        Assert.Equal("05321234567", valid.Value);

        Assert.False(PhoneNumber.TryCreate("abc", out var invalid));
        Assert.Null(invalid);
    }

    [Fact]
    public void FormatForDisplay_GroupsDigits()
    {
        Assert.Equal("0532 123 45 67", PhoneNumber.Create("+905321234567").FormatForDisplay());
    }

    [Fact]
    public void Equality_IsByValue()
    {
        var a = PhoneNumber.Create("0532 123 45 67");
        var b = PhoneNumber.Create("+90 (532) 123-45-67");
        var c = PhoneNumber.Create("0555 111 22 33");

        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.False(a != b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, c);
        Assert.False(a.Equals(null));
        Assert.Single(new HashSet<PhoneNumber> { a, b });
    }
}
