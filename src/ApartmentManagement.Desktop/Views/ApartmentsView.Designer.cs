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
            this.gridApartments = new System.Windows.Forms.DataGridView();
            this.colNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResidentCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnChangeStatus = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridApartments)).BeginInit();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // gridApartments
            //
            this.gridApartments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumber,
            this.colFloor,
            this.colStatus,
            this.colResidentCount,
            this.colCreatedAt});
            this.gridApartments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridApartments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridApartments.Size = new System.Drawing.Size(800, 400);
            this.gridApartments.Name = "gridApartments";
            this.gridApartments.TabIndex = 0;
            this.gridApartments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridApartments_CellDoubleClick);
            //
            // colNumber
            //
            this.colNumber.DataPropertyName = "ApartmentNumber";
            this.colNumber.FillWeight = 100F;
            this.colNumber.HeaderText = "Daire No";
            this.colNumber.Name = "colNumber";
            this.colNumber.ReadOnly = true;
            //
            // colFloor
            //
            this.colFloor.DataPropertyName = "Floor";
            this.colFloor.FillWeight = 60F;
            this.colFloor.HeaderText = "Kat";
            this.colFloor.Name = "colFloor";
            this.colFloor.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.DataPropertyName = "StatusDisplay";
            this.colStatus.FillWeight = 90F;
            this.colStatus.HeaderText = "Durum";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // colResidentCount
            //
            this.colResidentCount.DataPropertyName = "ResidentCount";
            this.colResidentCount.FillWeight = 80F;
            this.colResidentCount.HeaderText = "Sakin Sayısı";
            this.colResidentCount.Name = "colResidentCount";
            this.colResidentCount.ReadOnly = true;
            //
            // colCreatedAt
            //
            this.colCreatedAt.DataPropertyName = "CreatedAt";
            this.colCreatedAt.FillWeight = 90F;
            this.colCreatedAt.HeaderText = "Kayıt Tarihi";
            this.colCreatedAt.Name = "colCreatedAt";
            this.colCreatedAt.ReadOnly = true;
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
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnAdd
            //
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Text = "Ekle";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.Size = new System.Drawing.Size(90, 30);
            this.btnEdit.Text = "Düzenle";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Text = "Sil";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnChangeStatus
            //
            this.btnChangeStatus.Size = new System.Drawing.Size(120, 30);
            this.btnChangeStatus.Text = "Durum Değiştir";
            this.btnChangeStatus.UseVisualStyleBackColor = true;
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.TabIndex = 6;
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(90, 30);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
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

        private System.Windows.Forms.DataGridView gridApartments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFloor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResidentCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedAt;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblTitle;
    }
}
