namespace ApartmentManagement.Desktop.Forms
{
    partial class ApartmentEditForm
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
            this.lblNumber = new System.Windows.Forms.Label();
            this.txtNumber = new DesktopTextEdit();
            this.lblFloor = new System.Windows.Forms.Label();
            this.numFloor = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnSave = new DesktopButton();
            this.btnCancel = new DesktopButton();
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).BeginInit();
            this.SuspendLayout();
            //
            // lblNumber
            //
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new System.Drawing.Point(20, 23);
            this.lblNumber.Text = "Daire No:";
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.TabIndex = 0;
            //
            // txtNumber
            //
            this.txtNumber.Location = new System.Drawing.Point(130, 20);
            this.txtNumber.Size = new System.Drawing.Size(220, 23);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.TabIndex = 1;
            //
            // lblFloor
            //
            this.lblFloor.AutoSize = true;
            this.lblFloor.Location = new System.Drawing.Point(20, 58);
            this.lblFloor.Text = "Kat:";
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.TabIndex = 2;
            //
            // numFloor
            //
            this.numFloor.Location = new System.Drawing.Point(130, 55);
            this.numFloor.Size = new System.Drawing.Size(100, 23);
            this.numFloor.Name = "numFloor";
            this.numFloor.TabIndex = 3;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 93);
            this.lblStatus.Text = "Durum:";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 4;
            //
            // cmbStatus
            //
#if !USE_DEVEXPRESS
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbStatus.FormattingEnabled = true;
#endif
            this.cmbStatus.Location = new System.Drawing.Point(130, 90);
            this.cmbStatus.Size = new System.Drawing.Size(220, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.TabIndex = 5;
            //
            // lblHint
            //
            this.lblHint.Location = new System.Drawing.Point(20, 122);
            this.lblHint.Size = new System.Drawing.Size(340, 32);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Text = "Sakini olan daire \"Boş\", sakini olmayan daire \"Dolu\" yapılamaz; sakin eklenince durum otomatik \"Dolu\" olur.";
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 6;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(164, 162);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Kaydet";
#if !USE_DEVEXPRESS
            this.btnSave.UseVisualStyleBackColor = true;
#endif
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 7;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(260, 162);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "İptal";
#if !USE_DEVEXPRESS
            this.btnCancel.UseVisualStyleBackColor = true;
#endif
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 8;
            //
            // ApartmentEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.lblFloor);
            this.Controls.Add(this.numFloor);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(380, 205);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Daire";
            this.Name = "ApartmentEditForm";
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNumber;
        private DesktopTextEdit txtNumber;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.NumericUpDown numFloor;
        private System.Windows.Forms.Label lblStatus;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbStatus;
        private System.Windows.Forms.Label lblHint;
        private DesktopButton btnSave;
        private DesktopButton btnCancel;
    }
}
