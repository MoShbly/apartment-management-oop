namespace ApartmentManagement.Desktop
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelNav = new System.Windows.Forms.Panel();
            this.btnContacts = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnRequests = new System.Windows.Forms.Button();
            this.btnResidents = new System.Windows.Forms.Button();
            this.btnApartments = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelNav.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // panelNav
            //
            this.panelNav.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.panelNav.Controls.Add(this.btnContacts);
            this.panelNav.Controls.Add(this.btnReports);
            this.panelNav.Controls.Add(this.btnRequests);
            this.panelNav.Controls.Add(this.btnResidents);
            this.panelNav.Controls.Add(this.btnApartments);
            this.panelNav.Controls.Add(this.btnDashboard);
            this.panelNav.Controls.Add(this.lblAppTitle);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelNav.Location = new System.Drawing.Point(0, 0);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(230, 699);
            this.panelNav.TabIndex = 0;
            //
            // lblAppTitle
            //
            this.lblAppTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(0, 0);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblAppTitle.Size = new System.Drawing.Size(230, 104);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "Apartman Yönetimi\r\nArıza ve Talep Takip";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnDashboard
            //
            this.btnDashboard.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 80);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(230, 50);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Gösterge Paneli";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.NavigationButton_Click);
            //
            // btnApartments
            //
            this.btnApartments.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.btnApartments.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnApartments.FlatAppearance.BorderSize = 0;
            this.btnApartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApartments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnApartments.ForeColor = System.Drawing.Color.White;
            this.btnApartments.Location = new System.Drawing.Point(0, 126);
            this.btnApartments.Name = "btnApartments";
            this.btnApartments.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnApartments.Size = new System.Drawing.Size(230, 50);
            this.btnApartments.TabIndex = 2;
            this.btnApartments.Text = "Daireler";
            this.btnApartments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnApartments.UseVisualStyleBackColor = false;
            this.btnApartments.Click += new System.EventHandler(this.NavigationButton_Click);
            //
            // btnResidents
            //
            this.btnResidents.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.btnResidents.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnResidents.FlatAppearance.BorderSize = 0;
            this.btnResidents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResidents.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnResidents.ForeColor = System.Drawing.Color.White;
            this.btnResidents.Location = new System.Drawing.Point(0, 172);
            this.btnResidents.Name = "btnResidents";
            this.btnResidents.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnResidents.Size = new System.Drawing.Size(230, 50);
            this.btnResidents.TabIndex = 3;
            this.btnResidents.Text = "Sakinler";
            this.btnResidents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnResidents.UseVisualStyleBackColor = false;
            this.btnResidents.Click += new System.EventHandler(this.NavigationButton_Click);
            //
            // btnRequests
            //
            this.btnRequests.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.btnRequests.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRequests.FlatAppearance.BorderSize = 0;
            this.btnRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequests.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRequests.ForeColor = System.Drawing.Color.White;
            this.btnRequests.Location = new System.Drawing.Point(0, 218);
            this.btnRequests.Name = "btnRequests";
            this.btnRequests.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnRequests.Size = new System.Drawing.Size(230, 50);
            this.btnRequests.TabIndex = 4;
            this.btnRequests.Text = "Arıza Talepleri";
            this.btnRequests.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRequests.UseVisualStyleBackColor = false;
            this.btnRequests.Click += new System.EventHandler(this.NavigationButton_Click);
            //
            // btnReports
            //
            this.btnReports.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.btnReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 264);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(230, 50);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "Raporlar";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.NavigationButton_Click);
            //
            // btnContacts
            //
            this.btnContacts.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Navy;
            this.btnContacts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnContacts.FlatAppearance.BorderSize = 0;
            this.btnContacts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContacts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnContacts.ForeColor = System.Drawing.Color.White;
            this.btnContacts.Location = new System.Drawing.Point(0, 310);
            this.btnContacts.Name = "btnContacts";
            this.btnContacts.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnContacts.Size = new System.Drawing.Size(230, 50);
            this.btnContacts.TabIndex = 6;
            this.btnContacts.Text = "Rehber";
            this.btnContacts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnContacts.UseVisualStyleBackColor = false;
            this.btnContacts.Click += new System.EventHandler(this.NavigationButton_Click);
            //
            // panelContent
            //
            this.panelContent.BackColor = ApartmentManagement.Desktop.Common.UiTheme.Canvas;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(230, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelContent.Size = new System.Drawing.Size(970, 699);
            this.panelContent.TabIndex = 1;
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 699);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(70, 17);
            this.lblStatus.Text = "Veritabanı: -";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 721);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelNav);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi";
            this.panelNav.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnApartments;
        private System.Windows.Forms.Button btnResidents;
        private System.Windows.Forms.Button btnRequests;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnContacts;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
