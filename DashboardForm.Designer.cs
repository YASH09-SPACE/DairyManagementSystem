namespace DairyManagementSystem
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.pictureBoxLogoDashboard = new System.Windows.Forms.PictureBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.panelActiveIndicator = new System.Windows.Forms.Panel();
            this.btnMilkCollection = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnFarmers = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.timerTime = new System.Windows.Forms.Timer(this.components);
            this.panelTotalFarmers = new System.Windows.Forms.Panel();
            this.lblFarmerCount = new System.Windows.Forms.Label();
            this.lblFarmerTitle = new System.Windows.Forms.Label();
            this.panelTotalProducts = new System.Windows.Forms.Panel();
            this.lblProductCount = new System.Windows.Forms.Label();
            this.lblProductTitle = new System.Windows.Forms.Label();
            this.panelMilkCollection = new System.Windows.Forms.Panel();
            this.lblMilkCollectionCount = new System.Windows.Forms.Label();
            this.lblMilkCollectionTitle = new System.Windows.Forms.Label();
            this.panelPayout = new System.Windows.Forms.Panel();
            this.lblPayoutCount = new System.Windows.Forms.Label();
            this.lblPayoutTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.flowLayoutPanelCards = new System.Windows.Forms.FlowLayoutPanel();
            this.panelSales = new System.Windows.Forms.Panel();
            this.lblSalesCount = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogoDashboard)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.panelTotalFarmers.SuspendLayout();
            this.panelTotalProducts.SuspendLayout();
            this.panelMilkCollection.SuspendLayout();
            this.panelPayout.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.flowLayoutPanelCards.SuspendLayout();
            this.panelSales.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.DarkGreen;
            this.panelHeader.Controls.Add(this.pictureBoxLogoDashboard);
            this.panelHeader.Controls.Add(this.lblDate);
            this.panelHeader.Controls.Add(this.lblTime);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1600, 98);
            this.panelHeader.TabIndex = 0;
            // 
            // pictureBoxLogoDashboard
            // 
            this.pictureBoxLogoDashboard.Location = new System.Drawing.Point(16, 15);
            this.pictureBoxLogoDashboard.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxLogoDashboard.Name = "pictureBoxLogoDashboard";
            this.pictureBoxLogoDashboard.Size = new System.Drawing.Size(80, 74);
            this.pictureBoxLogoDashboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogoDashboard.TabIndex = 3;
            this.pictureBoxLogoDashboard.TabStop = false;
            // 
            // lblDate
            // 
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(1320, 60);
            this.lblDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(264, 18);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Tuesday, October 07, 2025";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTime
            // 
            this.lblTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Location = new System.Drawing.Point(1440, 26);
            this.lblTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(144, 26);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "00:12:38";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(456, 22);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(604, 54);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "DAIRY MANAGEMENT SYSTEM";
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(184)))), ((int)(((byte)(135)))));
            this.panelMenu.Controls.Add(this.btnReports);
            this.panelMenu.Controls.Add(this.btnSales);
            this.panelMenu.Controls.Add(this.panelActiveIndicator);
            this.panelMenu.Controls.Add(this.btnMilkCollection);
            this.panelMenu.Controls.Add(this.btnProducts);
            this.panelMenu.Controls.Add(this.btnFarmers);
            this.panelMenu.Controls.Add(this.btnDashboard);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 98);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(4);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(293, 799);
            this.panelMenu.TabIndex = 1;
            // 
            // btnReports
            // 
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnReports.Location = new System.Drawing.Point(0, 320);
            this.btnReports.Margin = new System.Windows.Forms.Padding(4);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(293, 62);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "  📋  Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnSales
            // 
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSales.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnSales.Location = new System.Drawing.Point(0, 258);
            this.btnSales.Margin = new System.Windows.Forms.Padding(4);
            this.btnSales.Name = "btnSales";
            this.btnSales.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSales.Size = new System.Drawing.Size(293, 62);
            this.btnSales.TabIndex = 4;
            this.btnSales.Text = "  🛒  Sales / Billing";
            this.btnSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSales.UseVisualStyleBackColor = true;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // panelActiveIndicator
            // 
            this.panelActiveIndicator.BackColor = System.Drawing.Color.DarkGreen;
            this.panelActiveIndicator.Location = new System.Drawing.Point(0, 25);
            this.panelActiveIndicator.Margin = new System.Windows.Forms.Padding(4);
            this.panelActiveIndicator.Name = "panelActiveIndicator";
            this.panelActiveIndicator.Size = new System.Drawing.Size(13, 62);
            this.panelActiveIndicator.TabIndex = 4;
            // 
            // btnMilkCollection
            // 
            this.btnMilkCollection.FlatAppearance.BorderSize = 0;
            this.btnMilkCollection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMilkCollection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMilkCollection.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnMilkCollection.Location = new System.Drawing.Point(0, 197);
            this.btnMilkCollection.Margin = new System.Windows.Forms.Padding(4);
            this.btnMilkCollection.Name = "btnMilkCollection";
            this.btnMilkCollection.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMilkCollection.Size = new System.Drawing.Size(293, 62);
            this.btnMilkCollection.TabIndex = 2;
            this.btnMilkCollection.Text = "  🥛  Milk Collection";
            this.btnMilkCollection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMilkCollection.UseVisualStyleBackColor = true;
            this.btnMilkCollection.Click += new System.EventHandler(this.btnMilkCollection_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnProducts.Location = new System.Drawing.Point(0, 135);
            this.btnProducts.Margin = new System.Windows.Forms.Padding(4);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnProducts.Size = new System.Drawing.Size(293, 62);
            this.btnProducts.TabIndex = 1;
            this.btnProducts.Text = "  📦  Products";
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.UseVisualStyleBackColor = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnFarmers
            // 
            this.btnFarmers.FlatAppearance.BorderSize = 0;
            this.btnFarmers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFarmers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnFarmers.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnFarmers.Location = new System.Drawing.Point(0, 80);
            this.btnFarmers.Margin = new System.Windows.Forms.Padding(4);
            this.btnFarmers.Name = "btnFarmers";
            this.btnFarmers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnFarmers.Size = new System.Drawing.Size(293, 62);
            this.btnFarmers.TabIndex = 0;
            this.btnFarmers.Text = "  👨‍🌾  Farmers";
            this.btnFarmers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFarmers.UseVisualStyleBackColor = true;
            this.btnFarmers.Click += new System.EventHandler(this.btnFarmers_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnDashboard.Location = new System.Drawing.Point(0, 25);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(4);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(293, 62);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "  📊  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // timerTime
            // 
            this.timerTime.Enabled = true;
            this.timerTime.Interval = 1000;
            this.timerTime.Tick += new System.EventHandler(this.timerTime_Tick);
            // 
            // panelTotalFarmers
            // 
            this.panelTotalFarmers.BackColor = System.Drawing.Color.DarkGreen;
            this.panelTotalFarmers.Controls.Add(this.lblFarmerCount);
            this.panelTotalFarmers.Controls.Add(this.lblFarmerTitle);
            this.panelTotalFarmers.Location = new System.Drawing.Point(27, 25);
            this.panelTotalFarmers.Margin = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.panelTotalFarmers.Name = "panelTotalFarmers";
            this.panelTotalFarmers.Size = new System.Drawing.Size(293, 148);
            this.panelTotalFarmers.TabIndex = 3;
            // 
            // lblFarmerCount
            // 
            this.lblFarmerCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblFarmerCount.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold);
            this.lblFarmerCount.ForeColor = System.Drawing.Color.White;
            this.lblFarmerCount.Location = new System.Drawing.Point(4, 23);
            this.lblFarmerCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFarmerCount.Name = "lblFarmerCount";
            this.lblFarmerCount.Size = new System.Drawing.Size(285, 68);
            this.lblFarmerCount.TabIndex = 0;
            this.lblFarmerCount.Text = "10";
            this.lblFarmerCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFarmerTitle
            // 
            this.lblFarmerTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblFarmerTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblFarmerTitle.ForeColor = System.Drawing.Color.White;
            this.lblFarmerTitle.Location = new System.Drawing.Point(4, 91);
            this.lblFarmerTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFarmerTitle.Name = "lblFarmerTitle";
            this.lblFarmerTitle.Size = new System.Drawing.Size(285, 34);
            this.lblFarmerTitle.TabIndex = 1;
            this.lblFarmerTitle.Text = "Total Farmers";
            this.lblFarmerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalProducts
            // 
            this.panelTotalProducts.BackColor = System.Drawing.Color.DarkGreen;
            this.panelTotalProducts.Controls.Add(this.lblProductCount);
            this.panelTotalProducts.Controls.Add(this.lblProductTitle);
            this.panelTotalProducts.Location = new System.Drawing.Point(374, 25);
            this.panelTotalProducts.Margin = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.panelTotalProducts.Name = "panelTotalProducts";
            this.panelTotalProducts.Size = new System.Drawing.Size(293, 148);
            this.panelTotalProducts.TabIndex = 4;
            // 
            // lblProductCount
            // 
            this.lblProductCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblProductCount.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold);
            this.lblProductCount.ForeColor = System.Drawing.Color.White;
            this.lblProductCount.Location = new System.Drawing.Point(4, 23);
            this.lblProductCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductCount.Name = "lblProductCount";
            this.lblProductCount.Size = new System.Drawing.Size(285, 68);
            this.lblProductCount.TabIndex = 0;
            this.lblProductCount.Text = "10";
            this.lblProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProductTitle
            // 
            this.lblProductTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblProductTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblProductTitle.ForeColor = System.Drawing.Color.White;
            this.lblProductTitle.Location = new System.Drawing.Point(4, 91);
            this.lblProductTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductTitle.Name = "lblProductTitle";
            this.lblProductTitle.Size = new System.Drawing.Size(285, 34);
            this.lblProductTitle.TabIndex = 1;
            this.lblProductTitle.Text = "Total Products";
            this.lblProductTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMilkCollection
            // 
            this.panelMilkCollection.BackColor = System.Drawing.Color.DarkGreen;
            this.panelMilkCollection.Controls.Add(this.lblMilkCollectionCount);
            this.panelMilkCollection.Controls.Add(this.lblMilkCollectionTitle);
            this.panelMilkCollection.Location = new System.Drawing.Point(27, 223);
            this.panelMilkCollection.Margin = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.panelMilkCollection.Name = "panelMilkCollection";
            this.panelMilkCollection.Size = new System.Drawing.Size(293, 148);
            this.panelMilkCollection.TabIndex = 5;
            // 
            // lblMilkCollectionCount
            // 
            this.lblMilkCollectionCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMilkCollectionCount.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblMilkCollectionCount.ForeColor = System.Drawing.Color.White;
            this.lblMilkCollectionCount.Location = new System.Drawing.Point(4, 23);
            this.lblMilkCollectionCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMilkCollectionCount.Name = "lblMilkCollectionCount";
            this.lblMilkCollectionCount.Size = new System.Drawing.Size(285, 68);
            this.lblMilkCollectionCount.TabIndex = 0;
            this.lblMilkCollectionCount.Text = "0.00 Ltr";
            this.lblMilkCollectionCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMilkCollectionTitle
            // 
            this.lblMilkCollectionTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMilkCollectionTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblMilkCollectionTitle.ForeColor = System.Drawing.Color.White;
            this.lblMilkCollectionTitle.Location = new System.Drawing.Point(4, 91);
            this.lblMilkCollectionTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMilkCollectionTitle.Name = "lblMilkCollectionTitle";
            this.lblMilkCollectionTitle.Size = new System.Drawing.Size(285, 34);
            this.lblMilkCollectionTitle.TabIndex = 1;
            this.lblMilkCollectionTitle.Text = "Today\'s Milk";
            this.lblMilkCollectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelPayout
            // 
            this.panelPayout.BackColor = System.Drawing.Color.DarkGreen;
            this.panelPayout.Controls.Add(this.lblPayoutCount);
            this.panelPayout.Controls.Add(this.lblPayoutTitle);
            this.panelPayout.Location = new System.Drawing.Point(374, 223);
            this.panelPayout.Margin = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.panelPayout.Name = "panelPayout";
            this.panelPayout.Size = new System.Drawing.Size(293, 148);
            this.panelPayout.TabIndex = 6;
            // 
            // lblPayoutCount
            // 
            this.lblPayoutCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPayoutCount.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblPayoutCount.ForeColor = System.Drawing.Color.White;
            this.lblPayoutCount.Location = new System.Drawing.Point(4, 23);
            this.lblPayoutCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPayoutCount.Name = "lblPayoutCount";
            this.lblPayoutCount.Size = new System.Drawing.Size(285, 68);
            this.lblPayoutCount.TabIndex = 0;
            this.lblPayoutCount.Text = "₹ 0.00";
            this.lblPayoutCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPayoutTitle
            // 
            this.lblPayoutTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPayoutTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblPayoutTitle.ForeColor = System.Drawing.Color.White;
            this.lblPayoutTitle.Location = new System.Drawing.Point(4, 91);
            this.lblPayoutTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPayoutTitle.Name = "lblPayoutTitle";
            this.lblPayoutTitle.Size = new System.Drawing.Size(285, 34);
            this.lblPayoutTitle.TabIndex = 1;
            this.lblPayoutTitle.Text = "Today\'s Payout";
            this.lblPayoutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Beige;
            this.panelMain.Controls.Add(this.flowLayoutPanelCards);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(293, 98);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1307, 799);
            this.panelMain.TabIndex = 7;
            // 
            // flowLayoutPanelCards
            // 
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalFarmers);
            this.flowLayoutPanelCards.Controls.Add(this.panelTotalProducts);
            this.flowLayoutPanelCards.Controls.Add(this.panelSales);
            this.flowLayoutPanelCards.Controls.Add(this.panelMilkCollection);
            this.flowLayoutPanelCards.Controls.Add(this.panelPayout);
            this.flowLayoutPanelCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCards.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelCards.Margin = new System.Windows.Forms.Padding(4);
            this.flowLayoutPanelCards.Name = "flowLayoutPanelCards";
            this.flowLayoutPanelCards.Size = new System.Drawing.Size(1307, 799);
            this.flowLayoutPanelCards.TabIndex = 7;
            // 
            // panelSales
            // 
            this.panelSales.BackColor = System.Drawing.Color.DarkGreen;
            this.panelSales.Controls.Add(this.lblSalesCount);
            this.panelSales.Controls.Add(this.lblSalesTitle);
            this.panelSales.Location = new System.Drawing.Point(721, 25);
            this.panelSales.Margin = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(293, 148);
            this.panelSales.TabIndex = 7;
            // 
            // lblSalesCount
            // 
            this.lblSalesCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSalesCount.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblSalesCount.ForeColor = System.Drawing.Color.White;
            this.lblSalesCount.Location = new System.Drawing.Point(4, 23);
            this.lblSalesCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSalesCount.Name = "lblSalesCount";
            this.lblSalesCount.Size = new System.Drawing.Size(285, 68);
            this.lblSalesCount.TabIndex = 0;
            this.lblSalesCount.Text = "₹ 0.00";
            this.lblSalesCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.lblSalesTitle.ForeColor = System.Drawing.Color.White;
            this.lblSalesTitle.Location = new System.Drawing.Point(4, 91);
            this.lblSalesTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(285, 34);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "Today\'s Sales";
            this.lblSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Beige;
            this.ClientSize = new System.Drawing.Size(1600, 897);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dairy Management System - Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogoDashboard)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelTotalFarmers.ResumeLayout(false);
            this.panelTotalProducts.ResumeLayout(false);
            this.panelMilkCollection.ResumeLayout(false);
            this.panelPayout.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.flowLayoutPanelCards.ResumeLayout(false);
            this.panelSales.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnFarmers;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Timer timerTime;
        private System.Windows.Forms.Panel panelTotalFarmers;
        private System.Windows.Forms.Label lblFarmerCount;
        private System.Windows.Forms.Label lblFarmerTitle;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Panel panelTotalProducts;
        private System.Windows.Forms.Label lblProductCount;
        private System.Windows.Forms.Label lblProductTitle;
        private System.Windows.Forms.Button btnMilkCollection;
        private System.Windows.Forms.Panel panelMilkCollection;
        private System.Windows.Forms.Label lblMilkCollectionCount;
        private System.Windows.Forms.Label lblMilkCollectionTitle;
        private System.Windows.Forms.Panel panelPayout;
        private System.Windows.Forms.Label lblPayoutCount;
        private System.Windows.Forms.Label lblPayoutTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCards;
        private System.Windows.Forms.Panel panelActiveIndicator;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Panel panelSales;
        private System.Windows.Forms.Label lblSalesCount;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.PictureBox pictureBoxLogoDashboard;
    }
}