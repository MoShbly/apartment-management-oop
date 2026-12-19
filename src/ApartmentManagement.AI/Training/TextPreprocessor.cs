using System.Globalization;
using System.Text;

namespace ApartmentManagement.AI.Training;

/// <summary>
/// Metin ön işleme: modele girmeden önce her açıklama aynı biçime getirilir.
/// ÖNEMLİ: Aynı işlem hem eğitimde hem tahminde uygulanır; aksi hâlde model eğitimde görmediği
/// biçimde metin alır ve başarımı düşer.
/// </summary>
public static class TextPreprocessor
{
    /// <summary>
    /// Türkçe kültür: "I" harfinin küçüğü "ı", "İ" harfinin küçüğü "i" olur.
    /// İngilizce/değişmez (invariant) kültürde "I" → "i" olurdu; bu Türkçe için yanlıştır.
    /// Bazı Linux kurulumlarında kültür verisi (ICU) yoksa değişmez kültüre düşülür;
    /// Türkçe harf sadeleştirme açık olduğu için sonuç yine aynıdır.
    /// </summary>
    private static readonly CultureInfo TurkishCulture = CreateTurkishCulture();

    /// <summary>
    /// Açıklamayı normalleştirir:
    /// 1) Türkçe kurallarla küçük harfe çevirir,
    /// 2) (isteğe bağlı) Türkçe karakterleri sadeleştirir: ı→i, ş→s, ğ→g, ü→u, ö→o, ç→c,
    /// 3) harf ve rakam dışındaki her şeyi (noktalama, kesme işareti) boşluğa çevirir,
    /// 4) fazla boşlukları tek boşluğa indirir.
    /// </summary>
    /// <param name="text">Ham metin.</param>
    /// <param name="foldTurkishCharacters">
    /// true ise Türkçe karakterler Latin karşılıklarına çevrilir. Neden? Kullanıcılar çoğu zaman
    /// klavye nedeniyle "asansör çalışmıyor" yerine "asansor calismiyor" yazar. Sadeleştirme sayesinde
    /// iki yazım da AYNI kelimeye dönüşür ve model ikisini ayrı kelime sanmaz (veri setindeki
    /// Türkçe karaktersiz örnekler de böylece diğer örneklerle eşleşir).
    /// </param>
    /// <returns>Normalleştirilmiş metin; girdi boşsa boş string.</returns>
    public static string Normalize(string? text, bool foldTurkishCharacters = true)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        // 'I' ve 'İ' önce elle çevrilir: kültür verisi (ICU) olmayan ortamlarda da sonuç aynı olur.
        string lower = text.Replace('I', 'ı').Replace('İ', 'i').ToLower(TurkishCulture);
        var builder = new StringBuilder(lower.Length);
        bool previousWasSpace = true; // baştaki boşlukları atmak için

        foreach (char original in lower)
        {
            char c = foldTurkishCharacters ? FoldTurkishCharacter(original) : original;

            if (c == '\u0307')
            {
                // Birleşik nokta (combining dot above): "İ" bazı kültürlerde "i̇" olarak küçültülür; noktayı at.
                continue;
            }

            if (char.IsLetterOrDigit(c))
            {
                builder.Append(c);
                previousWasSpace = false;
            }
            else if (!previousWasSpace)
            {
                // Noktalama, kesme işareti, tire, boşluk vb. → tek boşluk
                builder.Append(' ');
                previousWasSpace = true;
            }
        }

        return builder.ToString().TrimEnd();
    }

    /// <summary>Tek bir Türkçe (küçük) harfi Latin karşılığına çevirir; diğer karakterleri olduğu gibi bırakır.</summary>
    private static char FoldTurkishCharacter(char c) => c switch
    {
        // 'İ' ve 'I': tr-TR kültür verisi yoksa (invariant globalization) küçültme bunları değiştirmeyebilir.
        'ı' or 'İ' or 'I' => 'i',
        'ş' => 's',
        'ğ' => 'g',
        'ü' => 'u',
        'ö' => 'o',
        'ç' => 'c',
        'â' => 'a',
        'î' => 'i',
        'û' => 'u',
        _ => c
    };

    private static CultureInfo CreateTurkishCulture()
    {
        try
        {
            return CultureInfo.GetCultureInfo("tr-TR");
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.InvariantCulture;
        }
    }
}
