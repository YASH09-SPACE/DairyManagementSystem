// DairyManagementSystem/MilkCollectionForm.cs

using DairyManagementSystem.BLL;
using DairyManagementSystem.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class MilkCollectionForm : Form
    {
        public MilkCollectionForm()
        {
            InitializeComponent();
        }

        private void MilkCollectionForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadFarmersComboBox();
            LoadCollectionGrid();
        }

        private void StyleDataGridView()
        {
            dgvMilkCollection.BorderStyle = BorderStyle.None;
            dgvMilkCollection.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvMilkCollection.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMilkCollection.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvMilkCollection.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvMilkCollection.BackgroundColor = Color.White;
            dgvMilkCollection.EnableHeadersVisualStyles = false;
            dgvMilkCollection.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMilkCollection.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0);
            dgvMilkCollection.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMilkCollection.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadFarmersComboBox()
        {
            FarmersDAL dal = new FarmersDAL();
            DataTable farmersTable = dal.GetFarmersForComboBox();

            // This is how you bind a DataTable to a ComboBox
            cmbFarmers.DataSource = farmersTable;
            cmbFarmers.DisplayMember = "FarmerName"; // The column to show to the user
            cmbFarmers.ValueMember = "FarmerID";   // The column to use as the value
        }

        private void LoadCollectionGrid()
        {
            MilkCollectionDAL dal = new MilkCollectionDAL();
            dgvMilkCollection.DataSource = dal.GetCollectionsByDate(dtpCollectionDate.Value);
        }

        private void UpdateTotalAmount(object sender, EventArgs e)
        {
            // Calculate total amount whenever quantity or rate changes
            decimal quantity = numQuantity.Value;
            decimal rate = numRate.Value;
            decimal total = quantity * rate;
            txtTotalAmount.Text = total.ToString("0.00");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int farmerId = Convert.ToInt32(cmbFarmers.SelectedValue);
            DateTime date = dtpCollectionDate.Value;
            decimal fat = numFat.Value;
            decimal quantity = numQuantity.Value;
            decimal rate = numRate.Value;

            MilkCollectionBLL bll = new MilkCollectionBLL();
            bool isSuccess = bll.SaveCollection(farmerId, date, fat, quantity, rate);

            if (isSuccess)
            {
                MessageBox.Show("Transaction saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCollectionGrid(); // Refresh the grid to show the new entry
            }
            else
            {
                MessageBox.Show("Failed to save transaction. Check all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpCollectionDate_ValueChanged(object sender, EventArgs e)
        {
            // Refresh the grid whenever the user selects a new date
            LoadCollectionGrid();
        }
    }
}