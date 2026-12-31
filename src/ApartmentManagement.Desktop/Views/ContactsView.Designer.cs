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
            this.gridContacts = new DesktopGrid();
            this.lblInfo = new System.Windows.Forms.Label();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new DesktopTextEdit();
            this.btnSearch = new DesktopButton();
            this.btnRefresh = new DesktopButton();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridContacts)).BeginInit();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // gridContacts
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridContacts,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("FullName", "Ad Soyad", 140),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Role", "Rol", 100),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Phone", "Telefon", 100),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Email", "E-posta", 150),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ApartmentNumber", "Daire", 60));
            this.gridContacts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridContacts.Size = new System.Drawing.Size(800, 400);
            this.gridContacts.Name = "gridContacts";
            this.gridContacts.TabIndex = 0;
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
#if !USE_DEVEXPRESS
            this.btnSearch.UseVisualStyleBackColor = true;
#endif
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Yenile";
#if !USE_DEVEXPRESS
            this.btnRefresh.UseVisualStyleBackColor = true;
#endif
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

        private DesktopGrid gridContacts;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Label lblSearch;
        private DesktopTextEdit txtSearch;
        private DesktopButton btnSearch;
        private DesktopButton btnRefresh;
        private System.Windows.Forms.Label lblTitle;
    }
}
