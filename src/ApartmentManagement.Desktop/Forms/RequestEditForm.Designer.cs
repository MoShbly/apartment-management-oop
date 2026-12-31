namespace ApartmentManagement.Desktop.Forms
{
    partial class RequestEditForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblResident = new System.Windows.Forms.Label();
            this.cmbResident = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblTitleField = new System.Windows.Forms.Label();
            this.txtTitle = new DesktopTextEdit();
            this.lblDescriptionField = new System.Windows.Forms.Label();
            this.txtDescription = new DesktopMemo();
            this.btnSuggest = new DesktopButton();
            this.lblAiBusy = new System.Windows.Forms.Label();
            this.grpAi = new System.Windows.Forms.GroupBox();
            this.lblAiCategoryCaption = new System.Windows.Forms.Label();
            this.lblAiCategory = new System.Windows.Forms.Label();
            this.lblAiConfidenceCaption = new System.Windows.Forms.Label();
            this.lblAiConfidence = new System.Windows.Forms.Label();
            this.lblAiPriorityCaption = new System.Windows.Forms.Label();
            this.lblAiPriority = new System.Windows.Forms.Label();
            this.lblAiScoresCaption = new System.Windows.Forms.Label();
            this.lblAiScores = new System.Windows.Forms.Label();
            this.lblAiExplanation = new System.Windows.Forms.Label();
            this.lblLowConfidence = new System.Windows.Forms.Label();
            this.btnAcceptSuggestion = new DesktopButton();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbPriority = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblAiState = new System.Windows.Forms.Label();
            this.btnSave = new DesktopButton();
            this.btnCancel = new DesktopButton();
            this.grpAi.SuspendLayout();
            this.SuspendLayout();
            //
            // lblResident
            //
            this.lblResident.AutoSize = true;
            this.lblResident.Location = new System.Drawing.Point(20, 20);
            this.lblResident.Text = "Sakin:";
            this.lblResident.Name = "lblResident";
            this.lblResident.TabIndex = 0;
            //
            // cmbResident
            //
#if !USE_DEVEXPRESS
            this.cmbResident.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbResident.FormattingEnabled = true;
#endif
            this.cmbResident.Location = new System.Drawing.Point(130, 17);
            this.cmbResident.Size = new System.Drawing.Size(480, 23);
            this.cmbResident.Name = "cmbResident";
            this.cmbResident.TabIndex = 1;
            //
            // lblTitleField
            //
            this.lblTitleField.AutoSize = true;
            this.lblTitleField.Location = new System.Drawing.Point(20, 55);
            this.lblTitleField.Text = "Başlık:";
            this.lblTitleField.Name = "lblTitleField";
            this.lblTitleField.TabIndex = 2;
            //
            // txtTitle
            //
            this.txtTitle.Location = new System.Drawing.Point(130, 52);
            this.txtTitle.Size = new System.Drawing.Size(480, 23);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.TabIndex = 3;
            //
            // lblDescriptionField
            //
            this.lblDescriptionField.AutoSize = true;
            this.lblDescriptionField.Location = new System.Drawing.Point(20, 90);
            this.lblDescriptionField.Text = "Açıklama:";
            this.lblDescriptionField.Name = "lblDescriptionField";
            this.lblDescriptionField.TabIndex = 4;
            //
            // txtDescription
            //
            this.txtDescription.Location = new System.Drawing.Point(130, 87);
#if !USE_DEVEXPRESS
            this.txtDescription.AcceptsReturn = true;
#endif
#if !USE_DEVEXPRESS
            this.txtDescription.Multiline = true;
#endif
#if !USE_DEVEXPRESS
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
#endif
            this.txtDescription.Size = new System.Drawing.Size(480, 90);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 5;
            //
            // btnSuggest
            //
            this.btnSuggest.Location = new System.Drawing.Point(130, 187);
            this.btnSuggest.Size = new System.Drawing.Size(130, 30);
            this.btnSuggest.Text = "AI ile Öner";
#if !USE_DEVEXPRESS
            this.btnSuggest.UseVisualStyleBackColor = true;
#endif
            this.btnSuggest.Name = "btnSuggest";
            this.btnSuggest.TabIndex = 6;
            this.btnSuggest.Click += new System.EventHandler(this.btnSuggest_Click);
            //
            // lblAiBusy
            //
            this.lblAiBusy.AutoSize = true;
            this.lblAiBusy.Location = new System.Drawing.Point(270, 194);
            this.lblAiBusy.Text = "";
            this.lblAiBusy.ForeColor = System.Drawing.Color.DimGray;
            this.lblAiBusy.Name = "lblAiBusy";
            this.lblAiBusy.TabIndex = 7;
            //
            // grpAi
            //
            this.grpAi.Controls.Add(this.lblAiCategoryCaption);
            this.grpAi.Controls.Add(this.lblAiCategory);
            this.grpAi.Controls.Add(this.lblAiConfidenceCaption);
            this.grpAi.Controls.Add(this.lblAiConfidence);
            this.grpAi.Controls.Add(this.lblAiPriorityCaption);
            this.grpAi.Controls.Add(this.lblAiPriority);
            this.grpAi.Controls.Add(this.lblAiScoresCaption);
            this.grpAi.Controls.Add(this.lblAiScores);
            this.grpAi.Controls.Add(this.lblAiExplanation);
            this.grpAi.Controls.Add(this.lblLowConfidence);
            this.grpAi.Controls.Add(this.btnAcceptSuggestion);
            this.grpAi.Location = new System.Drawing.Point(20, 225);
            this.grpAi.Size = new System.Drawing.Size(600, 240);
            this.grpAi.Text = "Yapay Zekâ Önerisi";
            this.grpAi.Name = "grpAi";
            this.grpAi.TabIndex = 8;
            //
            // lblAiCategoryCaption
            //
            this.lblAiCategoryCaption.AutoSize = true;
            this.lblAiCategoryCaption.Location = new System.Drawing.Point(15, 28);
            this.lblAiCategoryCaption.Text = "Kategori:";
            this.lblAiCategoryCaption.Name = "lblAiCategoryCaption";
            this.lblAiCategoryCaption.TabIndex = 0;
            //
            // lblAiCategory
            //
            this.lblAiCategory.AutoSize = true;
            this.lblAiCategory.Location = new System.Drawing.Point(150, 28);
            this.lblAiCategory.Text = "-";
            this.lblAiCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAiCategory.Name = "lblAiCategory";
            this.lblAiCategory.TabIndex = 1;
            //
            // lblAiConfidenceCaption
            //
            this.lblAiConfidenceCaption.AutoSize = true;
            this.lblAiConfidenceCaption.Location = new System.Drawing.Point(15, 52);
            this.lblAiConfidenceCaption.Text = "Güven:";
            this.lblAiConfidenceCaption.Name = "lblAiConfidenceCaption";
            this.lblAiConfidenceCaption.TabIndex = 2;
            //
            // lblAiConfidence
            //
            this.lblAiConfidence.AutoSize = true;
            this.lblAiConfidence.Location = new System.Drawing.Point(150, 52);
            this.lblAiConfidence.Text = "-";
            this.lblAiConfidence.Name = "lblAiConfidence";
            this.lblAiConfidence.TabIndex = 3;
            //
            // lblAiPriorityCaption
            //
            this.lblAiPriorityCaption.AutoSize = true;
            this.lblAiPriorityCaption.Location = new System.Drawing.Point(15, 76);
            this.lblAiPriorityCaption.Text = "Önerilen öncelik:";
            this.lblAiPriorityCaption.Name = "lblAiPriorityCaption";
            this.lblAiPriorityCaption.TabIndex = 4;
            //
            // lblAiPriority
            //
            this.lblAiPriority.AutoSize = true;
            this.lblAiPriority.Location = new System.Drawing.Point(150, 76);
            this.lblAiPriority.Text = "-";
            this.lblAiPriority.Name = "lblAiPriority";
            this.lblAiPriority.TabIndex = 5;
            //
            // lblAiScoresCaption
            //
            this.lblAiScoresCaption.AutoSize = true;
            this.lblAiScoresCaption.Location = new System.Drawing.Point(15, 100);
            this.lblAiScoresCaption.Text = "En yüksek skorlar:";
            this.lblAiScoresCaption.Name = "lblAiScoresCaption";
            this.lblAiScoresCaption.TabIndex = 6;
            //
            // lblAiScores
            //
            this.lblAiScores.AutoSize = true;
            this.lblAiScores.Location = new System.Drawing.Point(150, 100);
            this.lblAiScores.Text = "-";
            this.lblAiScores.Name = "lblAiScores";
            this.lblAiScores.TabIndex = 7;
            //
            // lblAiExplanation
            //
            this.lblAiExplanation.Location = new System.Drawing.Point(15, 124);
            this.lblAiExplanation.Size = new System.Drawing.Size(570, 60);
            this.lblAiExplanation.Text = "Açıklamayı yazıp \"AI ile Öner\" butonuna basın. Öneri yalnızca yardımcıdır; kategori ve önceliği elle değiştirebilirsiniz.";
            this.lblAiExplanation.Name = "lblAiExplanation";
            this.lblAiExplanation.TabIndex = 8;
            //
            // lblLowConfidence
            //
            this.lblLowConfidence.AutoSize = true;
            this.lblLowConfidence.Location = new System.Drawing.Point(15, 190);
            this.lblLowConfidence.Text = "⚠ Güven düşük: lütfen kategoriyi kontrol edip gerekirse elle seçin.";
            this.lblLowConfidence.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLowConfidence.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLowConfidence.Visible = false;
            this.lblLowConfidence.Name = "lblLowConfidence";
            this.lblLowConfidence.TabIndex = 9;
            //
            // btnAcceptSuggestion
            //
            this.btnAcceptSuggestion.Location = new System.Drawing.Point(440, 200);
            this.btnAcceptSuggestion.Size = new System.Drawing.Size(145, 30);
            this.btnAcceptSuggestion.Text = "Öneriyi Kabul Et";
#if !USE_DEVEXPRESS
            this.btnAcceptSuggestion.UseVisualStyleBackColor = true;
#endif
            this.btnAcceptSuggestion.Enabled = false;
            this.btnAcceptSuggestion.Name = "btnAcceptSuggestion";
            this.btnAcceptSuggestion.TabIndex = 10;
            this.btnAcceptSuggestion.Click += new System.EventHandler(this.btnAcceptSuggestion_Click);
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(20, 483);
            this.lblCategory.Text = "Kategori:";
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.TabIndex = 9;
            //
            // cmbCategory
            //
#if !USE_DEVEXPRESS
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbCategory.FormattingEnabled = true;
#endif
            this.cmbCategory.Location = new System.Drawing.Point(130, 480);
            this.cmbCategory.Size = new System.Drawing.Size(200, 23);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.TabIndex = 10;
            //
            // lblPriority
            //
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(350, 483);
            this.lblPriority.Text = "Öncelik:";
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.TabIndex = 11;
            //
            // cmbPriority
            //
#if !USE_DEVEXPRESS
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbPriority.FormattingEnabled = true;
#endif
            this.cmbPriority.Location = new System.Drawing.Point(420, 480);
            this.cmbPriority.Size = new System.Drawing.Size(190, 23);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.TabIndex = 12;
            //
            // lblAiState
            //
            this.lblAiState.AutoSize = true;
            this.lblAiState.Location = new System.Drawing.Point(20, 520);
            this.lblAiState.Text = "";
            this.lblAiState.ForeColor = System.Drawing.Color.DimGray;
            this.lblAiState.Name = "lblAiState";
            this.lblAiState.TabIndex = 13;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(424, 562);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Kaydet";
#if !USE_DEVEXPRESS
            this.btnSave.UseVisualStyleBackColor = true;
#endif
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 14;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(520, 562);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "İptal";
#if !USE_DEVEXPRESS
            this.btnCancel.UseVisualStyleBackColor = true;
#endif
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 15;
            //
            // RequestEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblResident);
            this.Controls.Add(this.cmbResident);
            this.Controls.Add(this.lblTitleField);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblDescriptionField);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.btnSuggest);
            this.Controls.Add(this.lblAiBusy);
            this.Controls.Add(this.grpAi);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.cmbPriority);
            this.Controls.Add(this.lblAiState);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(640, 610);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Arıza Talebi";
            this.Name = "RequestEditForm";
            this.grpAi.ResumeLayout(false);
            this.grpAi.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblResident;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbResident;
        private System.Windows.Forms.Label lblTitleField;
        private DesktopTextEdit txtTitle;
        private System.Windows.Forms.Label lblDescriptionField;
        private DesktopMemo txtDescription;
        private DesktopButton btnSuggest;
        private System.Windows.Forms.Label lblAiBusy;
        private System.Windows.Forms.GroupBox grpAi;
        private System.Windows.Forms.Label lblAiCategoryCaption;
        private System.Windows.Forms.Label lblAiCategory;
        private System.Windows.Forms.Label lblAiConfidenceCaption;
        private System.Windows.Forms.Label lblAiConfidence;
        private System.Windows.Forms.Label lblAiPriorityCaption;
        private System.Windows.Forms.Label lblAiPriority;
        private System.Windows.Forms.Label lblAiScoresCaption;
        private System.Windows.Forms.Label lblAiScores;
        private System.Windows.Forms.Label lblAiExplanation;
        private System.Windows.Forms.Label lblLowConfidence;
        private DesktopButton btnAcceptSuggestion;
        private System.Windows.Forms.Label lblCategory;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbCategory;
        private System.Windows.Forms.Label lblPriority;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbPriority;
        private System.Windows.Forms.Label lblAiState;
        private DesktopButton btnSave;
        private DesktopButton btnCancel;
    }
}
