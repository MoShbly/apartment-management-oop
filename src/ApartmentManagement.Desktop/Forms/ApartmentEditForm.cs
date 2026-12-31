using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Desktop.Forms;

/// <summary>
/// Daire ekleme/düzenleme penceresi. Doğrulama ve benzersizlik kontrolü <see cref="IApartmentService"/> içindedir;
/// hata olursa pencere açık kalır ve Türkçe uyarı gösterilir, kullanıcı düzeltip tekrar kaydedebilir.
/// </summary>
public partial class ApartmentEditForm : DesktopForm
{
    private readonly ServiceRunner? _runner;
    private readonly ApartmentDto? _existing;

    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ApartmentEditForm()
    {
        InitializeComponent();
        ApplyDialogLayout();
    }

    /// <param name="runner">Servis çalıştırıcı.</param>
    /// <param name="existing">Düzenlenecek daire; null ise yeni daire eklenir.</param>
    public ApartmentEditForm(ServiceRunner runner, ApartmentDto? existing)
    {
        InitializeComponent();
        ApplyDialogLayout();
        _runner = runner;
        _existing = existing;

        // Giriş sınırları Domain sabitlerinden okunur (kural tek yerde: Apartment sınıfı).
        numFloor.Minimum = Apartment.MinFloor;
        numFloor.Maximum = Apartment.MaxFloor;
#if USE_DEVEXPRESS
        txtNumber.Properties.MaxLength = Apartment.MaxNumberLength;
#else
        txtNumber.MaxLength = Apartment.MaxNumberLength;
#endif

        cmbStatus.SetOptions(EnumOptions.ApartmentStatuses(), existing?.Status ?? ApartmentStatus.Vacant);
        if (existing is null)
        {
            Text = "Yeni Daire";
            numFloor.Value = 1;
        }
        else
        {
            Text = $"Daire Düzenle — {existing.ApartmentNumber}";
            txtNumber.Text = existing.ApartmentNumber;
            numFloor.Value = existing.Floor;
        }
    }

    private void ApplyDialogLayout()
    {
        var body = DialogLayout.Create(this, "Daire bilgileri", new Size(500, 360), btnSave, btnCancel);
        DialogLayout.AddField(body, lblNumber, txtNumber);
        DialogLayout.AddField(body, lblFloor, numFloor);
        DialogLayout.AddField(body, lblStatus, cmbStatus);
        DialogLayout.AddFullRow(body, lblHint);
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_runner is null || !cmbStatus.TryGetSelectedValue<ApartmentStatus>(out var status))
        {
            return;
        }

        var number = txtNumber.Text;
        var floor = (int)numFloor.Value;
        var existing = _existing;

        var saved = await UiOperation.RunAsync(this, "Daire kaydedilemedi", () => existing is null
            ? _runner.RunAsync<IApartmentService, ApartmentDto>(s => s.CreateAsync(new CreateApartmentDto(number, floor, status)))
            : _runner.RunAsync<IApartmentService, ApartmentDto>(s => s.UpdateAsync(existing.Id, new UpdateApartmentDto(number, floor, status))));

        if (saved)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
