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
            this.gridRequests = new DesktopGrid();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new DesktopMemo();
            this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new DesktopButton();
            this.btnEdit = new DesktopButton();
            this.btnDelete = new DesktopButton();
            this.btnChangeStatus = new DesktopButton();
            this.btnRefresh = new DesktopButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbPriority = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new ApartmentManagement.Desktop.Common.OptionPicker();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new DesktopTextEdit();
            this.btnFilter = new DesktopButton();
            this.btnClearFilter = new DesktopButton();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridRequests)).BeginInit();
            this.actionPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // gridRequests
            //
            ApartmentManagement.Desktop.Common.GridStyler.AddColumns(this.gridRequests,
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Id", "No", 40),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("Title", "Başlık", 160),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("CategoryDisplay", "Kategori", 80),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("PriorityDisplay", "Öncelik", 60),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("StatusDisplay", "Durum", 80),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ResidentFullName", "Sakin", 110),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("ApartmentNumber", "Daire", 50),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("AiSuggestedCategoryDisplay", "AI Önerisi", 80),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("AiConfidence", "AI Güveni", 60, Format: "P0"),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("IsAiSuggestionOverridden", "Öneri Değişti", 60, IsCheckBox: true),
                new ApartmentManagement.Desktop.Common.GridColumnSpec("CreatedAt", "Oluşturma", 90));
            this.gridRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRequests.Size = new System.Drawing.Size(800, 400);
            this.gridRequests.Name = "gridRequests";
            this.gridRequests.TabIndex = 0;
            ApartmentManagement.Desktop.Common.GridStyler.OnRowActivated(this.gridRequests, this.gridRequests_CellDoubleClick);
            ApartmentManagement.Desktop.Common.GridStyler.OnSelectionChanged(this.gridRequests, this.gridRequests_SelectionChanged);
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
#if !USE_DEVEXPRESS
            this.txtDescription.Multiline = true;
#endif
#if USE_DEVEXPRESS
            this.txtDescription.Properties.ReadOnly = true;
#else
            this.txtDescription.ReadOnly = true;
#endif
#if !USE_DEVEXPRESS
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
#endif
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
#if !USE_DEVEXPRESS
            this.btnAdd.UseVisualStyleBackColor = true;
#endif
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 0;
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
            this.btnEdit.TabIndex = 1;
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
            this.btnDelete.TabIndex = 2;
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
            this.btnChangeStatus.TabIndex = 3;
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
#if !USE_DEVEXPRESS
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbCategory.FormattingEnabled = true;
#endif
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
#if !USE_DEVEXPRESS
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbPriority.FormattingEnabled = true;
#endif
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
#if !USE_DEVEXPRESS
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
#endif
#if !USE_DEVEXPRESS
            this.cmbStatus.FormattingEnabled = true;
#endif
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
#if !USE_DEVEXPRESS
            this.btnFilter.UseVisualStyleBackColor = true;
#endif
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            //
            // btnClearFilter
            //
            this.btnClearFilter.Size = new System.Drawing.Size(80, 30);
            this.btnClearFilter.Text = "Temizle";
#if !USE_DEVEXPRESS
            this.btnClearFilter.UseVisualStyleBackColor = true;
#endif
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

        private DesktopGrid gridRequests;
        private System.Windows.Forms.Label lblDescription;
        private DesktopMemo txtDescription;
        private System.Windows.Forms.FlowLayoutPanel actionPanel;
        private DesktopButton btnAdd;
        private DesktopButton btnEdit;
        private DesktopButton btnDelete;
        private DesktopButton btnChangeStatus;
        private DesktopButton btnRefresh;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel filterPanel;
        private System.Windows.Forms.Label lblCategory;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbCategory;
        private System.Windows.Forms.Label lblPriority;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbPriority;
        private System.Windows.Forms.Label lblStatus;
        private ApartmentManagement.Desktop.Common.OptionPicker cmbStatus;
        private System.Windows.Forms.Label lblSearch;
        private DesktopTextEdit txtSearch;
        private DesktopButton btnFilter;
        private DesktopButton btnClearFilter;
        private System.Windows.Forms.Label lblTitle;
    }
}
