namespace ApartmentManagement.Desktop.Views
{
    partial class ContactsView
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gridContacts = new System.Windows.Forms.DataGridView();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInfo = new System.Windows.Forms.Label();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridContacts)).BeginInit();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // gridContacts
            //
            this.gridContacts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFullName,
            this.colRole,
            this.colPhone,
            this.colEmail,
            this.colApartment});
            this.gridContacts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridContacts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridContacts.Size = new System.Drawing.Size(800, 400);
            this.gridContacts.Name = "gridContacts";
            this.gridContacts.TabIndex = 0;
            //
            // colFullName
            //
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 140F;
            this.colFullName.HeaderText = "Ad Soyad";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            //
            // colRole
            //
            this.colRole.DataPropertyName = "Role";
            this.colRole.FillWeight = 100F;
            this.colRole.HeaderText = "Rol";
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            //
            // colPhone
            //
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.FillWeight = 100F;
            this.colPhone.HeaderText = "Telefon";
            this.colPhone.Name = "colPhone";
            this.colPhone.ReadOnly = true;
            //
            // colEmail
            //
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.FillWeight = 150F;
            this.colEmail.HeaderText = "E-posta";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            //
            // colApartment
            //
            this.colApartment.DataPropertyName = "ApartmentNumber";
            this.colApartment.FillWeight = 60F;
            this.colApartment.HeaderText = "Daire";
            this.colApartment.Name = "colApartment";
            this.colApartment.ReadOnly = true;
            //
            // lblInfo
            //
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfo.Size = new System.Drawing.Size(940, 40);
            this.lblInfo.Text = "Sakinler ve bina yöneticileri tek listede gösterilir. \"Rol\" sütunu her kişi için Person.GetRoleDescription() çağrısından gelir: Resident → \"Daire Sakini\", BuildingManager → \"Bina Yöneticisi\" (polimorfizm).";
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 1;
            //
            // toolbar
            //
            this.toolbar.Controls.Add(this.lblSearch);
            this.toolbar.Controls.Add(this.txtSearch);
            this.toolbar.Controls.Add(this.btnSearch);
            this.toolbar.Controls.Add(this.btnRefresh);
            this.toolbar.AutoSize = true;
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toolbar.Size = new System.Drawing.Size(800, 40);
            this.toolbar.Name = "toolbar";
            this.toolbar.TabIndex = 2;
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblSearch.Text = "Ad / telefon / e-posta:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            //
            // txtSearch
            //
            this.txtSearch.Size = new System.Drawing.Size(180, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            //
            // btnSearch
            //
            this.btnSearch.Size = new System.Drawing.Size(80, 30);
            this.btnSearch.Text = "Ara";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(37, 47, 63);
            this.lblTitle.Size = new System.Drawing.Size(800, 44);
            this.lblTitle.Text = "İletişim Rehberi";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 3;
            //
            // ContactsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridContacts);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.toolbar);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.White;
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(960, 640);
            this.Name = "ContactsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridContacts)).EndInit();
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridContacts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApartment;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblTitle;
    }
}
