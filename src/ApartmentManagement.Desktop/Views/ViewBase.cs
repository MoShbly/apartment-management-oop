using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Views;

/// <summary>
/// Kalıtım: tüm ekranların (UserControl) ortak temel sınıfı.
/// - <see cref="RefreshDataAsync"/> sanal (virtual) metottur; her ekran kendi verisini yükleyecek şekilde override eder
///   ve MainForm hangi ekran olursa olsun aynı çağrıyı yapar (polimorfizm).
/// - <see cref="RunSafeAsync"/> servis çağrılarını meşgul göstergesi ve tek tip hata gösterimiyle çalıştırır.
/// Not: Visual Studio tasarımcısı türetilmiş ekranları açarken bu sınıfı parametresiz yapıcıyla oluşturur;
/// bu yüzden sınıf abstract değildir ve parametresiz yapıcısı vardır.
/// </summary>
public class ViewBase : UserControl
{
    private readonly ServiceRunner? _runner;

    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ViewBase()
    {
    }

    protected ViewBase(ServiceRunner runner)
    {
        _runner = runner;
        Dock = DockStyle.Fill;
    }

    /// <summary>Application servislerine erişim (her çağrı kendi kapsamında çalışır).</summary>
    protected ServiceRunner Runner =>
        _runner ?? throw new InvalidOperationException("ServiceRunner verilmedi (parametresiz yapıcı yalnızca tasarımcı içindir).");

    /// <summary>Ekran her gösterildiğinde MainForm tarafından çağrılır.</summary>
    public virtual Task RefreshDataAsync() => Task.CompletedTask;

    /// <summary>İşlemi ekran devre dışıyken çalıştırır; hata olursa mesaj gösterir. Başarılıysa true.</summary>
    protected Task<bool> RunSafeAsync(string context, Func<Task> action) => UiOperation.RunAsync(this, context, action);

    /// <summary>"Önce bir satır seçin" bilgisi.</summary>
    protected void ShowSelectionHint(string itemName) =>
        MessageBox.Show(FindForm(), $"Lütfen önce listeden bir {itemName} seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Silme gibi geri alınamaz işlemler için onay sorar.</summary>
    protected bool Confirm(string message) =>
        MessageBox.Show(FindForm(), message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        == DialogResult.Yes;
}
