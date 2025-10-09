using DairyManagementSystem.BLL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm() { InitializeComponent(); }
        private void ActivateButton(Button senderBtn) { if (senderBtn == null) return; foreach (Control ctrl in panelMenu.Controls) { if (ctrl is Button) { ctrl.BackColor = Color.FromArgb(222, 184, 135); } } senderBtn.BackColor = Color.FromArgb(245, 245, 220); panelActiveIndicator.Height = senderBtn.Height; panelActiveIndicator.Top = senderBtn.Top; }
        private void LoadForm(Form frm) { panelMain.Controls.Clear(); frm.TopLevel = false; frm.FormBorderStyle = FormBorderStyle.None; frm.Dock = DockStyle.Fill; panelMain.Controls.Add(frm); frm.Show(); }
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // NEW: Set the logo in the header
            pictureBoxLogoDashboard.Image = Properties.Resources.my_logo;

            ActivateButton(btnDashboard);
            btnDashboard_Click(sender, e);
            timerTime_Tick(sender, e);
        }
        private void timerTime_Tick(object sender, EventArgs e) { lblTime.Text = DateTime.Now.ToString("HH:mm:ss"); lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy"); }
        private void btnDashboard_Click(object sender, EventArgs e) { ActivateButton(sender as Button); panelMain.Controls.Clear(); panelMain.Controls.Add(flowLayoutPanelCards); FarmersBLL farmersBll = new FarmersBLL(); lblFarmerCount.Text = farmersBll.GetTotalFarmers().ToString(); ProductsBLL productsBll = new ProductsBLL(); lblProductCount.Text = productsBll.GetTotalProducts().ToString(); MilkCollectionBLL milkBll = new MilkCollectionBLL(); var dailyTotals = milkBll.GetDailyCollectionTotal(DateTime.Today); lblMilkCollectionCount.Text = dailyTotals.TotalLiters.ToString("0.00") + " Ltr"; lblPayoutCount.Text = "₹ " + dailyTotals.TotalAmount.ToString("0.00"); SalesBLL salesBll = new SalesBLL(); lblSalesCount.Text = "₹ " + salesBll.GetDailySalesTotal(DateTime.Today).ToString("0.00"); }
        private void btnFarmers_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new FarmersForm()); }
        private void btnProducts_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new ProductsForm()); }
        private void btnMilkCollection_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new MilkCollectionForm()); }
        private void btnSales_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new SalesForm()); }
        // Find the btnReports_Click method and change it to the following:
        private void btnReports_Click(object sender, EventArgs e)
        {
            ActivateButton(sender as Button);
            // Instead of loading a specific report, we now load the report menu
            LoadForm(new ReportMenuForm());
        }
    }
}