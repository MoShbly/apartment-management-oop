namespace ApartmentManagement.Desktop.Views
{
    partial class DashboardView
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
            this.flowCards = new System.Windows.Forms.FlowLayoutPanel();
            this.cardApartments = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardResidents = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardRequests = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardOpen = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardPending = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardInProgress = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardCompleted = new ApartmentManagement.Desktop.Controls.StatCard();
            this.cardHighPriority = new ApartmentManagement.Desktop.Controls.StatCard();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblLastUpdated = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.flowCards.SuspendLayout();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            //
            // flowCards
            //
            this.flowCards.Controls.Add(this.cardApartments);
            this.flowCards.Controls.Add(this.cardResidents);
            this.flowCards.Controls.Add(this.cardRequests);
            this.flowCards.Controls.Add(this.cardOpen);
            this.flowCards.Controls.Add(this.cardPending);
            this.flowCards.Controls.Add(this.cardInProgress);
            this.flowCards.Controls.Add(this.cardCompleted);
            this.flowCards.Controls.Add(this.cardHighPriority);
            this.flowCards.AutoScroll = true;
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCards.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowCards.Size = new System.Drawing.Size(940, 500);
            this.flowCards.Name = "flowCards";
            this.flowCards.TabIndex = 0;
            //
            // cardApartments
            //
            this.cardApartments.AccentColor = System.Drawing.Color.SteelBlue;
            this.cardApartments.Size = new System.Drawing.Size(210, 100);
            this.cardApartments.Title = "Toplam Daire";
            this.cardApartments.Name = "cardApartments";
            this.cardApartments.TabIndex = 0;
            //
            // cardResidents
            //
            this.cardResidents.AccentColor = System.Drawing.Color.SteelBlue;
            this.cardResidents.Size = new System.Drawing.Size(210, 100);
            this.cardResidents.Title = "Toplam Sakin";
            this.cardResidents.Name = "cardResidents";
            this.cardResidents.TabIndex = 1;
            //
            // cardRequests
            //
            this.cardRequests.AccentColor = System.Drawing.Color.SteelBlue;
            this.cardRequests.Size = new System.Drawing.Size(210, 100);
            this.cardRequests.Title = "Toplam Talep";
            this.cardRequests.Name = "cardRequests";
            this.cardRequests.TabIndex = 2;
            //
            // cardOpen
            //
            this.cardOpen.AccentColor = System.Drawing.Color.DarkOrange;
            this.cardOpen.Size = new System.Drawing.Size(210, 100);
            this.cardOpen.Title = "Açık Talep";
            this.cardOpen.Name = "cardOpen";
            this.cardOpen.TabIndex = 3;
            //
            // cardPending
            //
            this.cardPending.AccentColor = System.Drawing.Color.DarkOrange;
            this.cardPending.Size = new System.Drawing.Size(210, 100);
            this.cardPending.Title = "Beklemede";
            this.cardPending.Name = "cardPending";
            this.cardPending.TabIndex = 4;
            //
            // cardInProgress
            //
            this.cardInProgress.AccentColor = System.Drawing.Color.RoyalBlue;
            this.cardInProgress.Size = new System.Drawing.Size(210, 100);
            this.cardInProgress.Title = "İşlemde";
            this.cardInProgress.Name = "cardInProgress";
            this.cardInProgress.TabIndex = 5;
            //
            // cardCompleted
            //
            this.cardCompleted.AccentColor = System.Drawing.Color.SeaGreen;
            this.cardCompleted.Size = new System.Drawing.Size(210, 100);
            this.cardCompleted.Title = "Tamamlandı";
            this.cardCompleted.Name = "cardCompleted";
            this.cardCompleted.TabIndex = 6;
            //
            // cardHighPriority
            //
            this.cardHighPriority.AccentColor = System.Drawing.Color.Firebrick;
            this.cardHighPriority.Size = new System.Drawing.Size(210, 100);
            this.cardHighPriority.Title = "Açık Yüksek Öncelikli";
            this.cardHighPriority.Name = "cardHighPriority";
            this.cardHighPriority.TabIndex = 7;
            //
            // toolbar
            //
            this.toolbar.Controls.Add(this.btnRefresh);
            this.toolbar.Controls.Add(this.lblLastUpdated);
            this.toolbar.AutoSize = true;
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toolbar.Size = new System.Drawing.Size(800, 40);
            this.toolbar.Name = "toolbar";
            this.toolbar.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblLastUpdated
            //
            this.lblLastUpdated.AutoSize = true;
            this.lblLastUpdated.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblLastUpdated.Text = "Son güncelleme: -";
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.TabIndex = 1;
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(37, 47, 63);
            this.lblTitle.Size = new System.Drawing.Size(800, 44);
            this.lblTitle.Text = "Gösterge Paneli";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 2;
            //
            // DashboardView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowCards);
            this.Controls.Add(this.toolbar);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.White;
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(960, 640);
            this.Name = "DashboardView";
            this.flowCards.ResumeLayout(false);
            this.flowCards.PerformLayout();
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowCards;
        private ApartmentManagement.Desktop.Controls.StatCard cardApartments;
        private ApartmentManagement.Desktop.Controls.StatCard cardResidents;
        private ApartmentManagement.Desktop.Controls.StatCard cardRequests;
        private ApartmentManagement.Desktop.Controls.StatCard cardOpen;
        private ApartmentManagement.Desktop.Controls.StatCard cardPending;
        private ApartmentManagement.Desktop.Controls.StatCard cardInProgress;
        private ApartmentManagement.Desktop.Controls.StatCard cardCompleted;
        private ApartmentManagement.Desktop.Controls.StatCard cardHighPriority;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblLastUpdated;
        private System.Windows.Forms.Label lblTitle;
    }
}
