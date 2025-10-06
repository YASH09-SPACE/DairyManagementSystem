using DairyManagementSystem.BLL;
using DairyManagementSystem.DAL;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DairyManagementSystem
{
    public partial class ProductsForm : Form
    {
        int productId = 0;

        public ProductsForm()
        {
            InitializeComponent();
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadProductsGrid();
        }

        private void StyleDataGridView()
        {
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadProductsGrid()
        {
            ProductsDAL productsDal = new ProductsDAL();
            dgvProducts.DataSource = productsDal.GetAllProducts();
        }

        private void ClearControls()
        {
            txtName.Text = "";
            txtUnit.Text = "";
            numPrice.Value = 0;
            productId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ProductsBLL bll = new ProductsBLL();
            bool isSuccess = bll.SaveProduct(txtName.Text, txtUnit.Text, numPrice.Value);

            if (isSuccess)
            {
                MessageBox.Show("Product saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductsGrid();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to save product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ProductsBLL bll = new ProductsBLL();
            bool isSuccess = bll.UpdateProduct(productId, txtName.Text, txtUnit.Text, numPrice.Value);

            if (isSuccess)
            {
                MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductsGrid();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to update product. Make sure a product is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                ProductsBLL bll = new ProductsBLL();
                bool isSuccess = bll.DeleteProduct(productId);
                if (isSuccess)
                {
                    MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductsGrid();
                    ClearControls();
                }
                else
                {
                    MessageBox.Show("Failed to delete product. Make sure a product is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void dgvProducts_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                productId = Convert.ToInt32(row.Cells[0].Value);
                txtName.Text = row.Cells[1].Value.ToString();
                txtUnit.Text = row.Cells[2].Value.ToString();
                numPrice.Value = Convert.ToDecimal(row.Cells[3].Value);
            }
        }
    }
}