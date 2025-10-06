using DairyManagementSystem.BLL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class SalesReportForm : Form
    {
        public SalesReportForm()
        {
            InitializeComponent();
        }

        private void SalesReportForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
        }

        private void StyleDataGridView()
        {
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtpFrom.Value;
            DateTime toDate = dtpTo.Value;

            SalesBLL bll = new SalesBLL();
            DataTable reportData = bll.GenerateSalesReport(fromDate, toDate);

            dgvReport.DataSource = reportData;
            CalculateTotal(reportData);
        }

        private void CalculateTotal(DataTable dt)
        {
            decimal totalSales = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalSales += Convert.ToDecimal(row["TotalPrice"]);
            }
            txtTotalSales.Text = "₹ " + totalSales.ToString("0.00");
        }
    }
}