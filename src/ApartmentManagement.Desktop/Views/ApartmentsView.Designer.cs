namespace ApartmentManagement.Desktop.Views
{
    partial class ApartmentsView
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
            this.gridApartments = new DesktopGrid();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new DesktopTextEdit();
            this.btnSearch = new DesktopButton();
            this.btnAdd = new DesktopButton();
            this.btnEdit = new DesktopButton();
            this.btnDelete = new DesktopButton();
            this.btnChangeStatus = new DesktopButton();
            this.btnRefresh = new DesktopButton();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridApartments)).BeginInit();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // gridApartments
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridApartments,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ApartmentNumber", "Daire No", 100),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Floor", "Kat", 60),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("StatusDisplay", "Durum", 90),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ResidentCount", "Sakin Sayısı", 80),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("CreatedAt", "Kayıt Tarihi", 90));
            this.gridApartments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridApartments.Size = new System.Drawing.Size(800, 400);
            this.gridApartments.Name = "gridApartments";
            this.gridApartments.TabIndex = 0;
            ApartmentManagement.Desktop.Common.GridStyler.OnRowActivated(this.gridApartments, this.gridApartments_CellDoubleClick);
            //
            // toolbar
            //
            this.toolbar.Controls.Add(this.lblSearch);
            this.toolbar.Controls.Add(this.txtSearch);
            this.toolbar.Controls.Add(this.btnSearch);
            this.toolbar.Controls.Add(this.btnAdd);
            this.toolbar.Controls.Add(this.btnEdit);
            this.toolbar.Controls.Add(this.btnDelete);
            this.toolbar.Controls.Add(this.btnChangeStatus);
            this.toolbar.Controls.Add(this.btnRefresh);
            this.toolbar.AutoSize = true;
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toolbar.Size = new System.Drawing.Size(800, 40);
            this.toolbar.Name = "toolbar";
            this.toolbar.TabIndex = 1;
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblSearch.Text = "Daire no:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            //
            // txtSearch
            //
            this.txtSearch.Size = new System.Drawing.Size(160, 23);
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
            // btnAdd
            //
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Text = "Ekle";
#if !USE_DEVEXPRESS
            this.btnAdd.UseVisualStyleBackColor = true;
#endif
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.Size = new System.Drawing.Size(90, 30);
            this.btnEdit.Text = "Düzenle";
#if !USE_DEVEXPRESS
            this.btnEdit.UseVisualStyleBackColor = true;
#endif
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Text = "Sil";
#if !USE_DEVEXPRESS
            this.btnDelete.UseVisualStyleBackColor = true;
#endif
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnChangeStatus
            //
            this.btnChangeStatus.Size = new System.Drawing.Size(120, 30);
            this.btnChangeStatus.Text = "Durum Değiştir";
#if !USE_DEVEXPRESS
            this.btnChangeStatus.UseVisualStyleBackColor = true;
#endif
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.TabIndex = 6;
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Yenile";
#if !USE_DEVEXPRESS
            this.btnRefresh.UseVisualStyleBackColor = true;
#endif
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(37, 47, 63);
            this.lblTitle.Size = new System.Drawing.Size(800, 44);
            this.lblTitle.Text = "Daireler";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 2;
            //
            // ApartmentsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridApartments);
            this.Controls.Add(this.toolbar);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.White;
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(960, 640);
            this.Name = "ApartmentsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridApartments)).EndInit();
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DesktopGrid gridApartments;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Label lblSearch;
        private DesktopTextEdit txtSearch;
        private DesktopButton btnSearch;
        private DesktopButton btnAdd;
        private DesktopButton btnEdit;
        private DesktopButton btnDelete;
        private DesktopButton btnChangeStatus;
        private DesktopButton btnRefresh;
        private System.Windows.Forms.Label lblTitle;
    }
}
