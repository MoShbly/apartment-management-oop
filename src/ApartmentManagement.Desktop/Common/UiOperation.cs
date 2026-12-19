namespace ApartmentManagement.Desktop.Common;

/// <summary>
/// Asenkron bir arayüz işlemini güvenli çalıştırır: işlem sürerken verilen kontrol (form/ekran) devre dışı
/// kalır ve bekleme imleci gösterilir (çift tıklama ve AI ilk eğitim gecikmesi için), hata olursa
/// <see cref="UiErrorHandler"/> ile gösterilir. İşlem başarılıysa true döner.
/// </summary>
public static class UiOperation
{
    public static async Task<bool> RunAsync(Control host, string context, Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(action);

        host.UseWaitCursor = true;
        host.Enabled = false;
        try
        {
            await action();
            return true;
        }
        catch (Exception ex)
        {
            UiErrorHandler.Show(host.FindForm() ?? host, ex, context);
            return false;
        }
        finally
        {
            host.Enabled = true;
            host.UseWaitCursor = false;
        }
    }
}
