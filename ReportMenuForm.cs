using System;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class ReportMenuForm : Form
    {
        public ReportMenuForm()
        {
            InitializeComponent();
        }

        private void btnMilkReport_Click(object sender, EventArgs e)
        {
            OpenForm(new MilkReportForm());
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            OpenForm(new SalesReportForm());
        }

        private void OpenForm(Form formToOpen)
        {
            // This will open the report form inside the main dashboard
            formToOpen.MdiParent = this.MdiParent;
            formToOpen.Show();
        }
    }
}