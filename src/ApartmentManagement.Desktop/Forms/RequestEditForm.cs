using System.Globalization;

using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Desktop.Common;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Desktop.Forms;

/// <summary>
/// Arıza talebi ekleme/düzenleme penceresi ve yapay zekâ önerisi.
/// Akış: kullanıcı açıklamayı yazar → "AI ile Öner" → <see cref="IMaintenanceRequestService.SuggestClassificationAsync"/>
/// → tahmin, güven, önerilen öncelik ve açıklama gösterilir → kullanıcı "Öneriyi Kabul Et" ile kutuları doldurur
/// veya kategoriyi/önceliği elle seçer (override). Yeni talepte AI önerisi (AiSuggestedCategory/AiConfidence)
/// kabul edilsin ya da edilmesin kaydedilir; böylece raporlarda "öneri değiştirildi mi" görülebilir.
/// </summary>
public partial class RequestEditForm : DesktopForm
{
    private readonly ServiceRunner? _runner;
    private readonly MaintenanceRequestDto? _existing;
    private ClassificationResult? _suggestion;

    /// <summary>Yalnızca Visual Studio tasarımcısı için.</summary>
    public RequestEditForm()
    {
        InitializeComponent();
        ApplyDialogLayout();
    }

    /// <param name="runner">Servis çalıştırıcı.</param>
    /// <param name="existing">Düzenlenecek talep; null ise yeni talep oluşturulur.</param>
    public RequestEditForm(ServiceRunner runner, MaintenanceRequestDto? existing)
    {
        InitializeComponent();
        ApplyDialogLayout();
        _runner = runner;
        _existing = existing;

        cmbCategory.SetOptions(EnumOptions.Categories(), existing?.Category ?? RequestCategory.Other);
        cmbPriority.SetOptions(EnumOptions.Priorities(), existing?.Priority ?? RequestPriority.Medium);
        cmbCategory.OptionChanged += (_, _) => UpdateAiState();
        cmbPriority.OptionChanged += (_, _) => UpdateAiState();

        if (existing is null)
        {
            Text = "Yeni Arıza Talebi";
        }
        else
        {
            Text = $"Talep Düzenle — #{existing.Id}";
            txtTitle.Text = existing.Title;
            txtDescription.Text = existing.Description;

            // Talebin sakini (ve dolayısıyla dairesi) sonradan değiştirilemez.
            cmbResident.SetOptions([new OptionItem<int>(existing.ResidentId, $"{existing.ResidentFullName} (Daire {existing.ApartmentNumber})")]);
            cmbResident.Enabled = false;
            if (existing.AiSuggestedCategoryDisplay is not null)
            {
                lblAiState.Text = $"Kayıtlı AI önerisi: {existing.AiSuggestedCategoryDisplay} "
                    + $"({(existing.AiConfidence ?? 0).ToString("P0", CultureInfo.CurrentCulture)}). "
                    + "Düzenlemede yeni öneri yalnızca yardımcıdır, kayıtlı öneri değişmez.";
            }
        }
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_runner is null || _existing is not null)
        {
            return;
        }

        var runner = _runner;
        await UiOperation.RunAsync(this, "Sakinler yüklenemedi", async () =>
        {
            var residents = await runner.RunAsync<IResidentService, IReadOnlyList<ResidentDto>>(s => s.GetAllAsync());
            var options = residents
                .OrderBy(r => r.ApartmentNumber, StringComparer.CurrentCulture)
                .ThenBy(r => r.FullName, StringComparer.CurrentCulture)
                .Select(r => new OptionItem<int>(r.Id, $"{r.FullName} (Daire {r.ApartmentNumber})"))
                .ToList();
            cmbResident.SetOptions(options);
        });

        if (cmbResident.OptionCount == 0)
        {
            btnSave.Enabled = false;
            MessageBox.Show(this, "Kayıtlı sakin yok. Talep oluşturmadan önce Sakinler ekranından bir sakin ekleyin.",
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void ApplyDialogLayout()
    {
        var body = DialogLayout.Create(this, "Arıza ve talep bilgileri", new Size(820, 750), btnSave, btnCancel);
        DialogLayout.AddField(body, lblResident, cmbResident);
        DialogLayout.AddField(body, lblTitleField, txtTitle);
        DialogLayout.AddField(body, lblDescriptionField, txtDescription, 100);
        DialogLayout.AddFullRow(body, btnSuggest);
        DialogLayout.AddFullRow(body, lblAiBusy);
        grpAi.SuspendLayout();
        grpAi.Controls.Clear();
        grpAi.AutoSize = true;
        grpAi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpAi.Font = UiTheme.Strong;
        grpAi.ForeColor = UiTheme.TealDark;
        grpAi.BackColor = UiTheme.Surface;
        grpAi.Padding = new Padding(10, 14, 10, 8);
        var suggestion = DialogLayout.CreateFields();
        DialogLayout.AddField(suggestion, lblAiCategoryCaption, lblAiCategory);
        DialogLayout.AddField(suggestion, lblAiConfidenceCaption, lblAiConfidence);
        DialogLayout.AddField(suggestion, lblAiPriorityCaption, lblAiPriority);
        DialogLayout.AddField(suggestion, lblAiScoresCaption, lblAiScores);
        DialogLayout.AddFullRow(suggestion, lblAiExplanation);
        DialogLayout.AddFullRow(suggestion, lblLowConfidence);
        DialogLayout.AddFullRow(suggestion, btnAcceptSuggestion);
        grpAi.Controls.Add(suggestion);
        grpAi.ResumeLayout(true);
        DialogLayout.AddFullRow(body, grpAi);
        DialogLayout.AddField(body, lblCategory, cmbCategory);
        DialogLayout.AddField(body, lblPriority, cmbPriority);
        DialogLayout.AddFullRow(body, lblAiState);
    }

    private async void btnSuggest_Click(object? sender, EventArgs e)
    {
        if (_runner is null)
        {
            return;
        }

        // Başlık + açıklama birlikte gönderilir: model daha fazla ipucu görür.
        var text = $"{txtTitle.Text} {txtDescription.Text}".Trim();
        var runner = _runner;
        ClassificationResult? result = null;

        // İlk tahminde model eğitilebilir (birkaç saniye): form devre dışı kalır, bilgi metni gösterilir.
        lblAiBusy.Text = "Model hazırlanıyor, lütfen bekleyin...";
        await UiOperation.RunAsync(this, "AI önerisi alınamadı", async () =>
            result = await runner.RunAsync<IMaintenanceRequestService, ClassificationResult>(
                s => s.SuggestClassificationAsync(text)));
        lblAiBusy.Text = string.Empty;

        if (result is not null)
        {
            ShowSuggestion(result);
        }
    }

    private void ShowSuggestion(ClassificationResult result)
    {
        _suggestion = result;
        var culture = CultureInfo.CurrentCulture;

        lblAiCategory.Text = result.PredictedCategory.ToDisplayName();
        lblAiConfidence.Text = result.CategoryConfidence.ToString("P0", culture);
        lblAiPriority.Text = $"{result.SuggestedPriority.ToDisplayName()} (güven {result.PriorityConfidence.ToString("P0", culture)})";
        lblAiScores.Text = string.Join("   ", result.CategoryScores
            .OrderByDescending(p => p.Value)
            .Take(3)
            .Select(p => $"{p.Key.ToDisplayName()} {p.Value.ToString("P0", culture)}"));
        lblAiExplanation.Text = result.Explanation;
        lblLowConfidence.Visible = result.IsLowConfidence;
        btnAcceptSuggestion.Enabled = true;
        UpdateAiState();
    }

    private void btnAcceptSuggestion_Click(object? sender, EventArgs e)
    {
        if (_suggestion is null)
        {
            return;
        }

        cmbCategory.SelectValue(_suggestion.PredictedCategory);
        cmbPriority.SelectValue(_suggestion.SuggestedPriority);
        UpdateAiState();
    }

    /// <summary>Kullanıcının seçimi AI önerisiyle aynı mı? (yalnızca bilgi amaçlı gösterim)</summary>
    private void UpdateAiState()
    {
        if (_suggestion is null || !cmbCategory.TryGetSelectedValue<RequestCategory>(out var category))
        {
            return;
        }

        lblAiState.Text = category == _suggestion.PredictedCategory
            ? "Seçilen kategori AI önerisiyle aynı (öneri kabul edildi)."
            : $"Kategori elle değiştirildi (AI önerisi: {_suggestion.PredictedCategory.ToDisplayName()}). Talep 'öneri değiştirildi' olarak kaydedilir.";
        if (_existing is not null)
        {
            lblAiState.Text += " (Düzenlemede kayıtlı öneri değişmez.)";
        }
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_runner is null
            || !cmbCategory.TryGetSelectedValue<RequestCategory>(out var category)
            || !cmbPriority.TryGetSelectedValue<RequestPriority>(out var priority))
        {
            return;
        }

        if (_existing is null && !cmbResident.TryGetSelectedValue<int>(out _))
        {
            MessageBox.Show(this, "Lütfen talebi oluşturan sakini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        cmbResident.TryGetSelectedValue<int>(out var residentId);
        var title = txtTitle.Text;
        var description = txtDescription.Text;
        var suggestion = _suggestion;
        var existing = _existing;
        var runner = _runner;

        var saved = await UiOperation.RunAsync(this, "Talep kaydedilemedi", () => existing is null
            ? runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(s => s.CreateAsync(
                new CreateMaintenanceRequestDto(
                    title,
                    description,
                    category,
                    priority,
                    residentId,
                    AiSuggestedCategory: suggestion?.PredictedCategory,
                    AiConfidence: suggestion?.CategoryConfidence)))
            : runner.RunAsync<IMaintenanceRequestService, MaintenanceRequestDto>(s => s.UpdateAsync(
                existing.Id, new UpdateMaintenanceRequestDto(title, description, category, priority))));

        if (saved)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
