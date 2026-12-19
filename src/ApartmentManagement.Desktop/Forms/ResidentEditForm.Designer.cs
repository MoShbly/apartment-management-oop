namespace ApartmentManagement.Desktop.Forms
{
    partial class ResidentEditForm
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
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhoneHint = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblApartment = new System.Windows.Forms.Label();
            this.cmbApartment = new System.Windows.Forms.ComboBox();
            this.lblOptional = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblFirstName
            //
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(20, 23);
            this.lblFirstName.Text = "Ad:";
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 0;
            //
            // txtFirstName
            //
            this.txtFirstName.Location = new System.Drawing.Point(130, 20);
            this.txtFirstName.Size = new System.Drawing.Size(270, 23);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.TabIndex = 1;
            //
            // lblLastName
            //
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(20, 58);
            this.lblLastName.Text = "Soyad:";
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 2;
            //
            // txtLastName
            //
            this.txtLastName.Location = new System.Drawing.Point(130, 55);
            this.txtLastName.Size = new System.Drawing.Size(270, 23);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.TabIndex = 3;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 93);
            this.lblPhone.Text = "Telefon:";
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 4;
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(130, 90);
            this.txtPhone.Size = new System.Drawing.Size(150, 23);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.TabIndex = 5;
            //
            // lblPhoneHint
            //
            this.lblPhoneHint.AutoSize = true;
            this.lblPhoneHint.Location = new System.Drawing.Point(290, 93);
            this.lblPhoneHint.Text = "örn. 0532 123 45 67";
            this.lblPhoneHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblPhoneHint.Name = "lblPhoneHint";
            this.lblPhoneHint.TabIndex = 6;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 128);
            this.lblEmail.Text = "E-posta:";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 7;
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(130, 125);
            this.txtEmail.Size = new System.Drawing.Size(270, 23);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 8;
            //
            // lblApartment
            //
            this.lblApartment.AutoSize = true;
            this.lblApartment.Location = new System.Drawing.Point(20, 163);
            this.lblApartment.Text = "Daire:";
            this.lblApartment.Name = "lblApartment";
            this.lblApartment.TabIndex = 9;
            //
            // cmbApartment
            //
            this.cmbApartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApartment.FormattingEnabled = true;
            this.cmbApartment.Location = new System.Drawing.Point(130, 160);
            this.cmbApartment.Size = new System.Drawing.Size(270, 23);
            this.cmbApartment.Name = "cmbApartment";
            this.cmbApartment.TabIndex = 10;
            //
            // lblOptional
            //
            this.lblOptional.AutoSize = true;
            this.lblOptional.Location = new System.Drawing.Point(20, 195);
            this.lblOptional.Text = "E-posta isteğe bağlıdır. Daire değiştirilirse sakin yeni daireye taşınır.";
            this.lblOptional.ForeColor = System.Drawing.Color.DimGray;
            this.lblOptional.Name = "lblOptional";
            this.lblOptional.TabIndex = 11;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(214, 222);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 12;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(310, 222);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 13;
            //
            // ResidentEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhoneHint);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblApartment);
            this.Controls.Add(this.cmbApartment);
            this.Controls.Add(this.lblOptional);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(430, 265);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sakin";
            this.Name = "ResidentEditForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPhoneHint;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblApartment;
        private System.Windows.Forms.ComboBox cmbApartment;
        private System.Windows.Forms.Label lblOptional;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
