using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;

namespace ApartmentManagement.Desktop.Forms;

/// <summary>
/// Sakin ekleme/düzenleme penceresi. Daire listesi <see cref="IApartmentService.GetAllAsync"/> ile yüklenir;
/// ad/telefon/e-posta doğrulaması <see cref="IResidentService"/> içindedir (hata olursa pencere açık kalır).
/// </summary>
public partial class ResidentEditForm : DesktopForm
{
    private readonly ServiceRunner? _runner;
    private readonly ResidentDto? _existing;

    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public ResidentEditForm()
    {
        InitializeComponent();
        ApplyDialogLayout();
    }

    /// <param name="runner">Servis çalıştırıcı.</param>
    /// <param name="existing">Düzenlenecek sakin; null ise yeni sakin eklenir.</param>
    public ResidentEditForm(ServiceRunner runner, ResidentDto? existing)
    {
        InitializeComponent();
        ApplyDialogLayout();
        _runner = runner;
        _existing = existing;

        Text = existing is null ? "Yeni Sakin" : $"Sakin Düzenle — {existing.FullName}";
        if (existing is not null)
        {
            txtFirstName.Text = existing.FirstName;
            txtLastName.Text = existing.LastName;
            txtPhone.Text = existing.PhoneNumber;
            txtEmail.Text = existing.Email;
        }
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_runner is null)
        {
            return;
        }

        var runner = _runner;
        await UiOperation.RunAsync(this, "Daireler yüklenemedi", async () =>
        {
            var apartments = await runner.RunAsync<IApartmentService, IReadOnlyList<ApartmentDto>>(s => s.GetAllAsync());
            var options = apartments
                .Select(a => new OptionItem<int>(a.Id, $"{a.ApartmentNumber} (Kat {a.Floor}, {a.StatusDisplay})"))
                .ToList();
            cmbApartment.SetOptions(options, _existing?.ApartmentId ?? 0);
        });

        if (cmbApartment.OptionCount == 0)
        {
            btnSave.Enabled = false;
            MessageBox.Show(this, "Kayıtlı daire yok. Sakin eklemeden önce Daireler ekranından bir daire ekleyin.",
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void ApplyDialogLayout()
    {
        var body = DialogLayout.Create(this, "Sakin bilgileri", new Size(580, 475), btnSave, btnCancel);
        DialogLayout.AddField(body, lblFirstName, txtFirstName);
        DialogLayout.AddField(body, lblLastName, txtLastName);
        DialogLayout.AddField(body, lblPhone, txtPhone);
        DialogLayout.AddFullRow(body, lblPhoneHint);
        DialogLayout.AddField(body, lblEmail, txtEmail);
        DialogLayout.AddField(body, lblApartment, cmbApartment);
        DialogLayout.AddFullRow(body, lblOptional);
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_runner is null)
        {
            return;
        }

        if (!cmbApartment.TryGetSelectedValue<int>(out var apartmentId))
        {
            MessageBox.Show(this, "Lütfen bir daire seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var firstName = txtFirstName.Text;
        var lastName = txtLastName.Text;
        var phone = txtPhone.Text;
        var email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;
        var existing = _existing;
        var runner = _runner;

        var saved = await UiOperation.RunAsync(this, "Sakin kaydedilemedi", () => existing is null
            ? runner.RunAsync<IResidentService, ResidentDto>(s => s.CreateAsync(
                new CreateResidentDto(firstName, lastName, phone, email, apartmentId)))
            : runner.RunAsync<IResidentService, ResidentDto>(s => s.UpdateAsync(
                existing.Id, new UpdateResidentDto(firstName, lastName, phone, email, apartmentId))));

        if (saved)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
