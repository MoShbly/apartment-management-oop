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
            this.gridCategory = new System.Windows.Forms.DataGridView();
            this.gridCategoryLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridCategoryCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridCategoryPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpPriority = new System.Windows.Forms.GroupBox();
            this.gridPriority = new System.Windows.Forms.DataGridView();
            this.gridPriorityLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPriorityCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPriorityPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.gridStatus = new System.Windows.Forms.DataGridView();
            this.gridStatusLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridStatusCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridStatusPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpOpenHigh = new System.Windows.Forms.GroupBox();
            this.gridOpenHigh = new System.Windows.Forms.DataGridView();
            this.colHighId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHighTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHighCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHighStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHighResident = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHighApartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHighCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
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
            this.gridCategory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridCategoryLabel,
            this.gridCategoryCount,
            this.gridCategoryPercent});
            this.gridCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCategory.Size = new System.Drawing.Size(800, 400);
            this.gridCategory.Name = "gridCategory";
            this.gridCategory.TabIndex = 0;
            //
            // gridCategoryLabel
            //
            this.gridCategoryLabel.DataPropertyName = "Label";
            this.gridCategoryLabel.FillWeight = 120F;
            this.gridCategoryLabel.HeaderText = "Grup";
            this.gridCategoryLabel.Name = "gridCategoryLabel";
            this.gridCategoryLabel.ReadOnly = true;
            //
            // gridCategoryCount
            //
            this.gridCategoryCount.DataPropertyName = "Count";
            this.gridCategoryCount.FillWeight = 60F;
            this.gridCategoryCount.HeaderText = "Adet";
            this.gridCategoryCount.Name = "gridCategoryCount";
            this.gridCategoryCount.ReadOnly = true;
            //
            // gridCategoryPercent
            //
            this.gridCategoryPercent.DataPropertyName = "Percentage";
            this.gridCategoryPercent.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "0.0" };
            this.gridCategoryPercent.FillWeight = 70F;
            this.gridCategoryPercent.HeaderText = "Yüzde (%)";
            this.gridCategoryPercent.Name = "gridCategoryPercent";
            this.gridCategoryPercent.ReadOnly = true;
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
            this.gridPriority.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridPriorityLabel,
            this.gridPriorityCount,
            this.gridPriorityPercent});
            this.gridPriority.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPriority.Size = new System.Drawing.Size(800, 400);
            this.gridPriority.Name = "gridPriority";
            this.gridPriority.TabIndex = 0;
            //
            // gridPriorityLabel
            //
            this.gridPriorityLabel.DataPropertyName = "Label";
            this.gridPriorityLabel.FillWeight = 120F;
            this.gridPriorityLabel.HeaderText = "Grup";
            this.gridPriorityLabel.Name = "gridPriorityLabel";
            this.gridPriorityLabel.ReadOnly = true;
            //
            // gridPriorityCount
            //
            this.gridPriorityCount.DataPropertyName = "Count";
            this.gridPriorityCount.FillWeight = 60F;
            this.gridPriorityCount.HeaderText = "Adet";
            this.gridPriorityCount.Name = "gridPriorityCount";
            this.gridPriorityCount.ReadOnly = true;
            //
            // gridPriorityPercent
            //
            this.gridPriorityPercent.DataPropertyName = "Percentage";
            this.gridPriorityPercent.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "0.0" };
            this.gridPriorityPercent.FillWeight = 70F;
            this.gridPriorityPercent.HeaderText = "Yüzde (%)";
            this.gridPriorityPercent.Name = "gridPriorityPercent";
            this.gridPriorityPercent.ReadOnly = true;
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
            this.gridStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridStatusLabel,
            this.gridStatusCount,
            this.gridStatusPercent});
            this.gridStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStatus.Size = new System.Drawing.Size(800, 400);
            this.gridStatus.Name = "gridStatus";
            this.gridStatus.TabIndex = 0;
            //
            // gridStatusLabel
            //
            this.gridStatusLabel.DataPropertyName = "Label";
            this.gridStatusLabel.FillWeight = 120F;
            this.gridStatusLabel.HeaderText = "Grup";
            this.gridStatusLabel.Name = "gridStatusLabel";
            this.gridStatusLabel.ReadOnly = true;
            //
            // gridStatusCount
            //
            this.gridStatusCount.DataPropertyName = "Count";
            this.gridStatusCount.FillWeight = 60F;
            this.gridStatusCount.HeaderText = "Adet";
            this.gridStatusCount.Name = "gridStatusCount";
            this.gridStatusCount.ReadOnly = true;
            //
            // gridStatusPercent
            //
            this.gridStatusPercent.DataPropertyName = "Percentage";
            this.gridStatusPercent.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "0.0" };
            this.gridStatusPercent.FillWeight = 70F;
            this.gridStatusPercent.HeaderText = "Yüzde (%)";
            this.gridStatusPercent.Name = "gridStatusPercent";
            this.gridStatusPercent.ReadOnly = true;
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
            this.gridOpenHigh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHighId,
            this.colHighTitle,
            this.colHighCategory,
            this.colHighStatus,
            this.colHighResident,
            this.colHighApartment,
            this.colHighCreatedAt});
            this.gridOpenHigh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridOpenHigh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOpenHigh.Size = new System.Drawing.Size(800, 400);
            this.gridOpenHigh.Name = "gridOpenHigh";
            this.gridOpenHigh.TabIndex = 0;
            //
            // colHighId
            //
            this.colHighId.DataPropertyName = "Id";
            this.colHighId.FillWeight = 40F;
            this.colHighId.HeaderText = "No";
            this.colHighId.Name = "colHighId";
            this.colHighId.ReadOnly = true;
            //
            // colHighTitle
            //
            this.colHighTitle.DataPropertyName = "Title";
            this.colHighTitle.FillWeight = 180F;
            this.colHighTitle.HeaderText = "Başlık";
            this.colHighTitle.Name = "colHighTitle";
            this.colHighTitle.ReadOnly = true;
            //
            // colHighCategory
            //
            this.colHighCategory.DataPropertyName = "CategoryDisplay";
            this.colHighCategory.FillWeight = 80F;
            this.colHighCategory.HeaderText = "Kategori";
            this.colHighCategory.Name = "colHighCategory";
            this.colHighCategory.ReadOnly = true;
            //
            // colHighStatus
            //
            this.colHighStatus.DataPropertyName = "StatusDisplay";
            this.colHighStatus.FillWeight = 80F;
            this.colHighStatus.HeaderText = "Durum";
            this.colHighStatus.Name = "colHighStatus";
            this.colHighStatus.ReadOnly = true;
            //
            // colHighResident
            //
            this.colHighResident.DataPropertyName = "ResidentFullName";
            this.colHighResident.FillWeight = 110F;
            this.colHighResident.HeaderText = "Sakin";
            this.colHighResident.Name = "colHighResident";
            this.colHighResident.ReadOnly = true;
            //
            // colHighApartment
            //
            this.colHighApartment.DataPropertyName = "ApartmentNumber";
            this.colHighApartment.FillWeight = 50F;
            this.colHighApartment.HeaderText = "Daire";
            this.colHighApartment.Name = "colHighApartment";
            this.colHighApartment.ReadOnly = true;
            //
            // colHighCreatedAt
            //
            this.colHighCreatedAt.DataPropertyName = "CreatedAt";
            this.colHighCreatedAt.FillWeight = 90F;
            this.colHighCreatedAt.HeaderText = "Oluşturma";
            this.colHighCreatedAt.Name = "colHighCreatedAt";
            this.colHighCreatedAt.ReadOnly = true;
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
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnExportCsv
            //
            this.btnExportCsv.Size = new System.Drawing.Size(130, 30);
            this.btnExportCsv.Text = "CSV Dışa Aktar";
            this.btnExportCsv.UseVisualStyleBackColor = true;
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
        private System.Windows.Forms.DataGridView gridCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridCategoryLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridCategoryCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridCategoryPercent;
        private System.Windows.Forms.GroupBox grpPriority;
        private System.Windows.Forms.DataGridView gridPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridPriorityLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridPriorityCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridPriorityPercent;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.DataGridView gridStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStatusLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStatusCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStatusPercent;
        private System.Windows.Forms.GroupBox grpOpenHigh;
        private System.Windows.Forms.DataGridView gridOpenHigh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighResident;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighApartment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHighCreatedAt;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Label lblGeneratedAt;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.SaveFileDialog saveCsvDialog;
    }
}
