namespace ApartmentManagement.Desktop.Views
{
    partial class ReportsView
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
            this.components = new System.ComponentModel.Container();
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpCategory = new System.Windows.Forms.GroupBox();
            this.gridCategory = new DesktopGrid();
            this.grpPriority = new System.Windows.Forms.GroupBox();
            this.gridPriority = new DesktopGrid();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.gridStatus = new DesktopGrid();
            this.grpOpenHigh = new System.Windows.Forms.GroupBox();
            this.gridOpenHigh = new DesktopGrid();
            this.lblSummary = new System.Windows.Forms.Label();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new DesktopButton();
            this.btnExportCsv = new DesktopButton();
            this.lblGeneratedAt = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.saveCsvDialog = new System.Windows.Forms.SaveFileDialog();
            this.tableLayout.SuspendLayout();
            this.grpCategory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategory)).BeginInit();
            this.grpPriority.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPriority)).BeginInit();
            this.grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStatus)).BeginInit();
            this.grpOpenHigh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOpenHigh)).BeginInit();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // tableLayout
            //
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.Controls.Add(this.grpCategory, 0, 0);
            this.tableLayout.Controls.Add(this.grpPriority, 1, 0);
            this.tableLayout.Controls.Add(this.grpStatus, 2, 0);
            this.tableLayout.Controls.Add(this.grpOpenHigh, 0, 1);
            this.tableLayout.SetColumnSpan(this.grpOpenHigh, 3);
            this.tableLayout.ColumnCount = 3;
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.RowCount = 2;
            this.tableLayout.Size = new System.Drawing.Size(940, 480);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.TabIndex = 0;
            //
            // grpCategory
            //
            this.grpCategory.Controls.Add(this.gridCategory);
            this.grpCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCategory.Size = new System.Drawing.Size(300, 200);
            this.grpCategory.Text = "Kategoriye göre";
            this.grpCategory.Name = "grpCategory";
            this.grpCategory.TabIndex = 0;
            //
            // gridCategory
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridCategory,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Label", "Grup", 120),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Count", "Adet", 60),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Percentage", "Yüzde (%)", 70, Format: "0.0"));
            this.gridCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCategory.Size = new System.Drawing.Size(800, 400);
            this.gridCategory.Name = "gridCategory";
            this.gridCategory.TabIndex = 0;
            //
            // grpPriority
            //
            this.grpPriority.Controls.Add(this.gridPriority);
            this.grpPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPriority.Size = new System.Drawing.Size(300, 200);
            this.grpPriority.Text = "Önceliğe göre";
            this.grpPriority.Name = "grpPriority";
            this.grpPriority.TabIndex = 1;
            //
            // gridPriority
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridPriority,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Label", "Grup", 120),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Count", "Adet", 60),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Percentage", "Yüzde (%)", 70, Format: "0.0"));
            this.gridPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPriority.Size = new System.Drawing.Size(800, 400);
            this.gridPriority.Name = "gridPriority";
            this.gridPriority.TabIndex = 0;
            //
            // grpStatus
            //
            this.grpStatus.Controls.Add(this.gridStatus);
            this.grpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStatus.Size = new System.Drawing.Size(300, 200);
            this.grpStatus.Text = "Duruma göre";
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.TabIndex = 2;
            //
            // gridStatus
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridStatus,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Label", "Grup", 120),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Count", "Adet", 60),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Percentage", "Yüzde (%)", 70, Format: "0.0"));
            this.gridStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStatus.Size = new System.Drawing.Size(800, 400);
            this.gridStatus.Name = "gridStatus";
            this.gridStatus.TabIndex = 0;
            //
            // grpOpenHigh
            //
            this.grpOpenHigh.Controls.Add(this.gridOpenHigh);
            this.grpOpenHigh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOpenHigh.Size = new System.Drawing.Size(300, 200);
            this.grpOpenHigh.Text = "Açık ve yüksek öncelikli talepler";
            this.grpOpenHigh.Name = "grpOpenHigh";
            this.grpOpenHigh.TabIndex = 3;
            //
            // gridOpenHigh
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridOpenHigh,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Id", "No", 40),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Title", "Başlık", 180),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("CategoryDisplay", "Kategori", 80),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("StatusDisplay", "Durum", 80),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ResidentFullName", "Sakin", 110),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ApartmentNumber", "Daire", 50),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("CreatedAt", "Oluşturma", 90));
            this.gridOpenHigh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOpenHigh.Size = new System.Drawing.Size(800, 400);
            this.gridOpenHigh.Name = "gridOpenHigh";
            this.gridOpenHigh.TabIndex = 0;
            //
            // lblSummary
            //
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSummary.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblSummary.Size = new System.Drawing.Size(940, 56);
            this.lblSummary.Text = "Rapor yükleniyor...";
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 1;
            //
            // toolbar
            //
            this.toolbar.Controls.Add(this.btnRefresh);
            this.toolbar.Controls.Add(this.btnExportCsv);
            this.toolbar.Controls.Add(this.lblGeneratedAt);
            this.toolbar.AutoSize = true;
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toolbar.Size = new System.Drawing.Size(800, 40);
            this.toolbar.Name = "toolbar";
            this.toolbar.TabIndex = 2;
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Yenile";
#if !USE_DEVEXPRESS
            this.btnRefresh.UseVisualStyleBackColor = true;
#endif
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnExportCsv
            //
            this.btnExportCsv.Size = new System.Drawing.Size(130, 30);
            this.btnExportCsv.Text = "CSV Dışa Aktar";
#if !USE_DEVEXPRESS
            this.btnExportCsv.UseVisualStyleBackColor = true;
#endif
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.TabIndex = 1;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            //
            // lblGeneratedAt
            //
            this.lblGeneratedAt.AutoSize = true;
            this.lblGeneratedAt.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblGeneratedAt.Text = "Oluşturulma: -";
            this.lblGeneratedAt.Name = "lblGeneratedAt";
            this.lblGeneratedAt.TabIndex = 2;
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(37, 47, 63);
            this.lblTitle.Size = new System.Drawing.Size(800, 44);
            this.lblTitle.Text = "Raporlar";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 3;
            //
            // saveCsvDialog
            //
            this.saveCsvDialog.DefaultExt = "csv";
            this.saveCsvDialog.Filter = "CSV dosyası (*.csv)|*.csv";
            this.saveCsvDialog.Title = "Talepleri CSV olarak kaydet";
            //
            // ReportsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayout);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.toolbar);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.White;
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(960, 640);
            this.Name = "ReportsView";
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            this.grpCategory.ResumeLayout(false);
            this.grpCategory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategory)).EndInit();
            this.grpPriority.ResumeLayout(false);
            this.grpPriority.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPriority)).EndInit();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStatus)).EndInit();
            this.grpOpenHigh.ResumeLayout(false);
            this.grpOpenHigh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOpenHigh)).EndInit();
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.GroupBox grpCategory;
        private DesktopGrid gridCategory;
        private System.Windows.Forms.GroupBox grpPriority;
        private DesktopGrid gridPriority;
        private System.Windows.Forms.GroupBox grpStatus;
        private DesktopGrid gridStatus;
        private System.Windows.Forms.GroupBox grpOpenHigh;
        private DesktopGrid gridOpenHigh;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private DesktopButton btnRefresh;
        private DesktopButton btnExportCsv;
        private System.Windows.Forms.Label lblGeneratedAt;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.SaveFileDialog saveCsvDialog;
    }
}
