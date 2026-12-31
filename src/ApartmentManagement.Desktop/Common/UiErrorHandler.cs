using System.IO;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Desktop.Common;

/// <summary>
/// Tek tip hata gösterimi (tüm formlar bunu kullanır):
/// - DomainException (iş kuralı/doğrulama): mesaj Türkçedir, uyarı olarak aynen gösterilir.
/// - Dosya hataları: kısa açıklama gösterilir ve günlüğe yazılır.
/// - Diğer her şey: genel Türkçe mesaj; teknik ayrıntı yalnızca günlük dosyasına yazılır.
/// Polimorfizm: tek bir "catch (Exception)" içinde gerçek hata türüne göre davranış seçilir.
/// </summary>
public static class UiErrorHandler
{
    public static void Show(IWin32Window? owner, Exception exception, string context)
    {
        ArgumentNullException.ThrowIfNull(exception);

        switch (exception)
        {
            case DomainException domainException:
                MessageBox.Show(owner, domainException.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;

            case IOException or UnauthorizedAccessException:
                AppLog.Error(context, exception);
                MessageBox.Show(
                    owner,
                    $"Dosya işlemi tamamlanamadı. Dosyanın başka bir programda açık olmadığından ve klasöre yazma izniniz olduğundan emin olun.{Environment.NewLine}{Environment.NewLine}{exception.Message}",
                    "Dosya Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                break;

            default:
                var logFile = AppLog.Error(context, exception);
                ShowUnexpected(owner, logFile);
                break;
        }
    }

    /// <summary>Genel (beklenmeyen) hata mesajı.</summary>
    public static void ShowUnexpected(IWin32Window? owner, string logFile)
    {
        MessageBox.Show(
            owner,
            $"Beklenmeyen bir hata oluştu ve işlem tamamlanamadı.{Environment.NewLine}{Environment.NewLine}"
            + $"Teknik ayrıntılar günlük dosyasına yazıldı:{Environment.NewLine}{logFile}",
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
