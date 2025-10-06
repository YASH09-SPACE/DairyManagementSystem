// DairyManagementSystem/MilkReportForm.cs

using DairyManagementSystem.BLL;
using DairyManagementSystem.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class MilkReportForm : Form
    {
        public MilkReportForm()
        {
            InitializeComponent();
        }

        private void MilkReportForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadFarmersComboBox();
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

        private void LoadFarmersComboBox()
        {
            FarmersDAL dal = new FarmersDAL();
            DataTable farmersTable = dal.GetFarmersForComboBox();

            // Create a new row for the "All Farmers" option
            DataRow row = farmersTable.NewRow();
            row["FarmerID"] = 0;
            row["FarmerName"] = "All Farmers";
            farmersTable.Rows.InsertAt(row, 0); // Insert it at the top

            cmbFarmers.DataSource = farmersTable;
            cmbFarmers.DisplayMember = "FarmerName";
            cmbFarmers.ValueMember = "FarmerID";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtpFrom.Value;
            DateTime toDate = dtpTo.Value;
            int farmerId = Convert.ToInt32(cmbFarmers.SelectedValue);

            MilkCollectionBLL bll = new MilkCollectionBLL();
            DataTable reportData = bll.GenerateMilkCollectionReport(fromDate, toDate, farmerId);

            dgvReport.DataSource = reportData;

            // Calculate and display totals
            CalculateTotals(reportData);
        }

        private void CalculateTotals(DataTable dt)
        {
            decimal totalLiters = 0;
            decimal totalPayout = 0;

            foreach (DataRow row in dt.Rows)
            {
                totalLiters += Convert.ToDecimal(row["QuantityLiters"]);
                totalPayout += Convert.ToDecimal(row["TotalAmount"]);
            }

            txtTotalLiters.Text = totalLiters.ToString("0.00") + " Ltr";
            txtTotalPayout.Text = "₹ " + totalPayout.ToString("0.00");
        }
    }
}