namespace ApartmentManagement.Desktop.Views
{
    partial class MaintenanceRequestsView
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
            this.gridRequests = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriority = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResident = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAiCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAiConfidence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAiOverridden = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnChangeStatus = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridRequests)).BeginInit();
            this.actionPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // gridRequests
            //
            this.gridRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colTitle,
            this.colCategory,
            this.colPriority,
            this.colStatus,
            this.colResident,
            this.colApartment,
            this.colAiCategory,
            this.colAiConfidence,
            this.colAiOverridden,
            this.colCreatedAt});
            this.gridRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRequests.Size = new System.Drawing.Size(800, 400);
            this.gridRequests.Name = "gridRequests";
            this.gridRequests.TabIndex = 0;
            this.gridRequests.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridRequests_CellDoubleClick);
            this.gridRequests.SelectionChanged += new System.EventHandler(this.gridRequests_SelectionChanged);
            //
            // colId
            //
            this.colId.DataPropertyName = "Id";
            this.colId.FillWeight = 40F;
            this.colId.HeaderText = "No";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            //
            // colTitle
            //
            this.colTitle.DataPropertyName = "Title";
            this.colTitle.FillWeight = 160F;
            this.colTitle.HeaderText = "Başlık";
            this.colTitle.Name = "colTitle";
            this.colTitle.ReadOnly = true;
            //
            // colCategory
            //
            this.colCategory.DataPropertyName = "CategoryDisplay";
            this.colCategory.FillWeight = 80F;
            this.colCategory.HeaderText = "Kategori";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            //
            // colPriority
            //
            this.colPriority.DataPropertyName = "PriorityDisplay";
            this.colPriority.FillWeight = 60F;
            this.colPriority.HeaderText = "Öncelik";
            this.colPriority.Name = "colPriority";
            this.colPriority.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.DataPropertyName = "StatusDisplay";
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Durum";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // colResident
            //
            this.colResident.DataPropertyName = "ResidentFullName";
            this.colResident.FillWeight = 110F;
            this.colResident.HeaderText = "Sakin";
            this.colResident.Name = "colResident";
            this.colResident.ReadOnly = true;
            //
            // colApartment
            //
            this.colApartment.DataPropertyName = "ApartmentNumber";
            this.colApartment.FillWeight = 50F;
            this.colApartment.HeaderText = "Daire";
            this.colApartment.Name = "colApartment";
            this.colApartment.ReadOnly = true;
            //
            // colAiCategory
            //
            this.colAiCategory.DataPropertyName = "AiSuggestedCategoryDisplay";
            this.colAiCategory.FillWeight = 80F;
            this.colAiCategory.HeaderText = "AI Önerisi";
            this.colAiCategory.Name = "colAiCategory";
            this.colAiCategory.ReadOnly = true;
            //
            // colAiConfidence
            //
            this.colAiConfidence.DataPropertyName = "AiConfidence";
            this.colAiConfidence.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { Format = "P0" };
            this.colAiConfidence.FillWeight = 60F;
            this.colAiConfidence.HeaderText = "AI Güveni";
            this.colAiConfidence.Name = "colAiConfidence";
            this.colAiConfidence.ReadOnly = true;
            //
            // colAiOverridden
            //
            this.colAiOverridden.DataPropertyName = "IsAiSuggestionOverridden";
            this.colAiOverridden.FillWeight = 60F;
            this.colAiOverridden.HeaderText = "Öneri Değişti";
            this.colAiOverridden.Name = "colAiOverridden";
            this.colAiOverridden.ReadOnly = true;
            //
            // colCreatedAt
            //
            this.colCreatedAt.DataPropertyName = "CreatedAt";
            this.colCreatedAt.FillWeight = 90F;
            this.colCreatedAt.HeaderText = "Oluşturma";
            this.colCreatedAt.Name = "colCreatedAt";
            this.colCreatedAt.ReadOnly = true;
            //
            // lblDescription
            //
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDescription.Size = new System.Drawing.Size(800, 24);
            this.lblDescription.Text = "Seçili talebin açıklaması:";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 1;
            //
            // txtDescription
            //
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtDescription.Multiline = true;
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(800, 70);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 2;
            //
            // actionPanel
            //
            this.actionPanel.Controls.Add(this.btnAdd);
            this.actionPanel.Controls.Add(this.btnEdit);
            this.actionPanel.Controls.Add(this.btnDelete);
            this.actionPanel.Controls.Add(this.btnChangeStatus);
            this.actionPanel.Controls.Add(this.btnRefresh);
            this.actionPanel.Controls.Add(this.lblCount);
            this.actionPanel.AutoSize = true;
            this.actionPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.actionPanel.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.actionPanel.Size = new System.Drawing.Size(800, 40);
            this.actionPanel.Name = "actionPanel";
            this.actionPanel.TabIndex = 3;
            //
            // btnAdd
            //
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.Text = "Yeni Talep";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.Size = new System.Drawing.Size(90, 30);
            this.btnEdit.Text = "Düzenle";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Text = "Sil";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnChangeStatus
            //
            this.btnChangeStatus.Size = new System.Drawing.Size(120, 30);
            this.btnChangeStatus.Text = "Durum Değiştir";
            this.btnChangeStatus.UseVisualStyleBackColor = true;
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.TabIndex = 3;
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblCount.Text = "Toplam: 0";
            this.lblCount.Name = "lblCount";
            this.lblCount.TabIndex = 5;
            //
            // filterPanel
            //
            this.filterPanel.Controls.Add(this.lblCategory);
            this.filterPanel.Controls.Add(this.cmbCategory);
            this.filterPanel.Controls.Add(this.lblPriority);
            this.filterPanel.Controls.Add(this.cmbPriority);
            this.filterPanel.Controls.Add(this.lblStatus);
            this.filterPanel.Controls.Add(this.cmbStatus);
            this.filterPanel.Controls.Add(this.lblSearch);
            this.filterPanel.Controls.Add(this.txtSearch);
            this.filterPanel.Controls.Add(this.btnFilter);
            this.filterPanel.Controls.Add(this.btnClearFilter);
            this.filterPanel.AutoSize = true;
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.filterPanel.Size = new System.Drawing.Size(800, 40);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.TabIndex = 4;
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblCategory.Text = "Kategori:";
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.TabIndex = 0;
            //
            // cmbCategory
            //
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Size = new System.Drawing.Size(120, 23);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.TabIndex = 1;
            //
            // lblPriority
            //
            this.lblPriority.AutoSize = true;
            this.lblPriority.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblPriority.Text = "Öncelik:";
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.TabIndex = 2;
            //
            // cmbPriority
            //
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriority.FormattingEnabled = true;
            this.cmbPriority.Size = new System.Drawing.Size(100, 23);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.TabIndex = 3;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblStatus.Text = "Durum:";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 4;
            //
            // cmbStatus
            //
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Size = new System.Drawing.Size(120, 23);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.TabIndex = 5;
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblSearch.Text = "Ara:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 6;
            //
            // txtSearch
            //
            this.txtSearch.Size = new System.Drawing.Size(150, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 7;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            //
            // btnFilter
            //
            this.btnFilter.Size = new System.Drawing.Size(80, 30);
            this.btnFilter.Text = "Filtrele";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            //
            // btnClearFilter
            //
            this.btnClearFilter.Size = new System.Drawing.Size(80, 30);
            this.btnClearFilter.Text = "Temizle";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.TabIndex = 9;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(37, 47, 63);
            this.lblTitle.Size = new System.Drawing.Size(800, 44);
            this.lblTitle.Text = "Arıza Talepleri";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 5;
            //
            // MaintenanceRequestsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridRequests);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.actionPanel);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.White;
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(960, 640);
            this.Name = "MaintenanceRequestsView";
            ((System.ComponentModel.ISupportInitialize)(this.gridRequests)).EndInit();
            this.actionPanel.ResumeLayout(false);
            this.actionPanel.PerformLayout();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResident;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApartment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAiCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAiConfidence;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAiOverridden;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedAt;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.FlowLayoutPanel actionPanel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel filterPanel;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Label lblTitle;
    }
}
