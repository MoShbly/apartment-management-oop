namespace ApartmentManagement.Desktop.Forms
{
    partial class SelectOptionForm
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
            this.lblPrompt = new System.Windows.Forms.Label();
            this.cmbOptions = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.btnSave = new DesktopButton();
            this.btnCancel = new DesktopButton();
            this.SuspendLayout();
            //
            // lblPrompt
            //
            this.lblPrompt.Location = new System.Drawing.Point(20, 12);
            this.lblPrompt.Size = new System.Drawing.Size(340, 38);
            this.lblPrompt.Text = "Seçiniz:";
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.TabIndex = 0;
            //
            // cmbOptions
            //
#if !USE_DEVEXPRESS
            this.cmbOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbOptions.FormattingEnabled = true;
#endif
            this.cmbOptions.Location = new System.Drawing.Point(20, 55);
            this.cmbOptions.Size = new System.Drawing.Size(340, 23);
            this.cmbOptions.Name = "cmbOptions";
            this.cmbOptions.TabIndex = 1;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(174, 100);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Tamam";
#if !USE_DEVEXPRESS
            this.btnSave.UseVisualStyleBackColor = true;
#endif
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 2;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(270, 100);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "İptal";
#if !USE_DEVEXPRESS
            this.btnCancel.UseVisualStyleBackColor = true;
#endif
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 3;
            //
            // SelectOptionForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblPrompt);
            this.Controls.Add(this.cmbOptions);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(380, 145);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Seçim";
            this.Name = "SelectOptionForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPrompt;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbOptions;
        private DesktopButton btnSave;
        private DesktopButton btnCancel;
    }
}
