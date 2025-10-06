using System;
using System.Drawing; // Add this for colors
using System.Windows.Forms;
using DairyManagementSystem.DAL;
using DairyManagementSystem.BLL; // IMPORTANT: Add the new BLL namespace

namespace DairyManagementSystem
{
    public partial class FarmersForm : Form
    {
        int farmerId = 0;
        public FarmersForm()
        {
            InitializeComponent();
        }

        private void FarmersForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadFarmersGrid();
        }
       

        // Method to apply custom styles to the DataGridView
        private void StyleDataGridView()
        {
            dgvFarmers.BorderStyle = BorderStyle.None;
            dgvFarmers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvFarmers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFarmers.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvFarmers.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvFarmers.BackgroundColor = Color.White;

            dgvFarmers.EnableHeadersVisualStyles = false;
            dgvFarmers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvFarmers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0); // Dark Green
            dgvFarmers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFarmers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        // Method to load or reload the data
        private void LoadFarmersGrid()
        {
            FarmersDAL farmersDal = new FarmersDAL();
            dgvFarmers.DataSource = farmersDal.GetAllFarmers();
        }

        // Helper method to clear input fields
        private void ClearControls()
        {
            txtName.Text = "";
            txtContact.Text = "";
            txtAddress.Text = "";
            farmerId = 0; // Reset the selected farmer ID
        }
        // NEW: Event to populate textboxes when a row header is clicked
        private void dgvFarmers_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                // Check if the click is on a valid row (and not the header column itself)
                if (e.RowIndex >= 0)
                {
                    int rowIndex = e.RowIndex;
                    DataGridViewRow row = dgvFarmers.Rows[rowIndex];

                    // Let's get the ID and show it in a message box to be 100% sure
                    string capturedId = row.Cells[0].Value.ToString();
         

                    // Now, assign the values
                    farmerId = Convert.ToInt32(row.Cells[0].Value);
                    txtName.Text = row.Cells[1].Value.ToString();
                    txtContact.Text = row.Cells[2].Value.ToString();
                    txtAddress.Text = row.Cells[3].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                // If ANY error happens while reading the data, this message box will appear
                MessageBox.Show("An error occurred while reading the row data: " + ex.Message);
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Update button clicked. The current Farmer ID is: " + farmerId);

            // 1. Get the values from the UI
            string name = txtName.Text;
            string contact = txtContact.Text;
            string address = txtAddress.Text;

            // 2. Call the BLL to process the update
            FarmersBLL farmersBll = new FarmersBLL();
            bool isSuccess = farmersBll.UpdateFarmer(farmerId, name, contact, address);

            // 3. Give feedback to the user
            if (isSuccess)
            {
                MessageBox.Show("Farmer details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFarmersGrid();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to update details. Make sure a farmer is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // EVENT: Save Button Click
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Get the values from the UI
            string name = txtName.Text;
            string contact = txtContact.Text;
            string address = txtAddress.Text;

            // 2. Call the BLL to process the save operation
            FarmersBLL farmersBll = new FarmersBLL();
            bool isSuccess = farmersBll.SaveFarmer(name, contact, address);

            // 3. Give feedback to the user
            if (isSuccess)
            {
                MessageBox.Show("Farmer saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFarmersGrid(); // Refresh the grid to show the new farmer
                ClearControls();   // Clear the textboxes for the next entry
            }
            else
            {
                MessageBox.Show("Failed to save farmer. Please check your input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // NEW: Event for the Delete button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Delete button clicked. The current Farmer ID is: " + farmerId);
               
            // Show a confirmation dialog before deleting
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this farmer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                // Call BLL to delete
                FarmersBLL farmersBll = new FarmersBLL();
                bool isSuccess = farmersBll.DeleteFarmer(farmerId);

                if (isSuccess)
                {
                    MessageBox.Show("Farmer deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadFarmersGrid();
                    ClearControls();
                }
                else
                {
                    MessageBox.Show("Failed to delete farmer. Make sure a farmer is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // NEW: Event for the Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }
    }
}