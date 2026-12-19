using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Desktop.Common;

/// <summary>
/// ComboBox öğesi: değer + Türkçe görünen metin. ComboBox, öğenin ToString() sonucunu gösterir.
/// Generic (T): aynı sınıf enum'lar, nullable enum'lar ("Tümü") ve Id'ler için kullanılır.
/// </summary>
public sealed record OptionItem<T>(T Value, string Text)
{
    public override string ToString() => Text;
}

/// <summary>Enum değerlerinden Türkçe metinli ComboBox öğeleri üretir.</summary>
public static class EnumOptions
{
    public const string AllText = "Tümü";

    public static IReadOnlyList<OptionItem<RequestCategory>> Categories() => Create<RequestCategory>(c => c.ToDisplayName());

    public static IReadOnlyList<OptionItem<RequestPriority>> Priorities() => Create<RequestPriority>(p => p.ToDisplayName());

    public static IReadOnlyList<OptionItem<RequestStatus>> Statuses() => Create<RequestStatus>(s => s.ToDisplayName());

    public static IReadOnlyList<OptionItem<ApartmentStatus>> ApartmentStatuses() => Create<ApartmentStatus>(s => s.ToDisplayName());

    /// <summary>Filtre için: başta "Tümü" (null) seçeneği bulunan liste.</summary>
    public static IReadOnlyList<OptionItem<TEnum?>> WithAll<TEnum>(IEnumerable<OptionItem<TEnum>> items)
        where TEnum : struct, Enum =>
        [new OptionItem<TEnum?>(null, AllText), .. items.Select(i => new OptionItem<TEnum?>(i.Value, i.Text))];

    private static List<OptionItem<TEnum>> Create<TEnum>(Func<TEnum, string> displayName)
        where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Select(v => new OptionItem<TEnum>(v, displayName(v))).ToList();
}

/// <summary>ComboBox'a OptionItem doldurma / seçili değeri okuma yardımcıları.</summary>
public static class ComboBoxExtensions
{
    public static void SetOptions<T>(this ComboBox comboBox, IEnumerable<OptionItem<T>> items, T? selectedValue = default)
    {
        ArgumentNullException.ThrowIfNull(comboBox);
        comboBox.BeginUpdate();
        comboBox.Items.Clear();
        foreach (var item in items)
        {
            comboBox.Items.Add(item);
        }

        comboBox.EndUpdate();
        comboBox.SelectValue(selectedValue);
    }

    /// <summary>Değeri eşleşen öğeyi seçer; bulunamazsa ilk öğe seçilir.</summary>
    public static void SelectValue<T>(this ComboBox comboBox, T? value)
    {
        ArgumentNullException.ThrowIfNull(comboBox);
        for (var i = 0; i < comboBox.Items.Count; i++)
        {
            if (comboBox.Items[i] is OptionItem<T> item && EqualityComparer<T>.Default.Equals(item.Value, value))
            {
                comboBox.SelectedIndex = i;
                return;
            }
        }

        comboBox.SelectedIndex = comboBox.Items.Count > 0 ? 0 : -1;
    }

    /// <summary>Seçili öğenin değeri; seçim yoksa false döner.</summary>
    public static bool TryGetSelectedValue<T>(this ComboBox comboBox, out T value)
    {
        ArgumentNullException.ThrowIfNull(comboBox);
        if (comboBox.SelectedItem is OptionItem<T> item)
        {
            value = item.Value;
            return true;
        }

        value = default!;
        return false;
    }
}
