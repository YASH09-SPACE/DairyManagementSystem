// DairyManagementSystem/SalesForm.cs

using DairyManagementSystem.BLL;
using DairyManagementSystem.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DairyManagementSystem
{
    public partial class SalesForm : Form
    {
        // This DataTable will hold the items for the current bill in memory
        DataTable billDt = new DataTable();

        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadProductsComboBox();
            CreateBillDataTable();
        }

        private void StyleDataGridView()
        {
            dgvBill.BorderStyle = BorderStyle.None;
            dgvBill.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvBill.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBill.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvBill.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvBill.BackgroundColor = Color.White;
            dgvBill.EnableHeadersVisualStyles = false;
            dgvBill.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvBill.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0);
            dgvBill.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBill.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void CreateBillDataTable()
        {
            // Define the columns for our in-memory bill
            billDt.Columns.Add("ProductID", typeof(int));
            billDt.Columns.Add("ProductName", typeof(string));
            billDt.Columns.Add("Price", typeof(decimal));
            billDt.Columns.Add("Quantity", typeof(int));
            billDt.Columns.Add("Total", typeof(decimal));

            // Set this DataTable as the source for our DataGridView
            dgvBill.DataSource = billDt;
        }

        private void LoadProductsComboBox()
        {
            ProductsDAL dal = new ProductsDAL();
            DataTable productsTable = dal.GetProductsForComboBox();
            cmbProducts.DataSource = productsTable;
            cmbProducts.DisplayMember = "ProductName";
            cmbProducts.ValueMember = "ProductID";
        }

        private void UpdateItemTotal(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem != null)
            {
                DataRowView selectedProduct = (DataRowView)cmbProducts.SelectedItem;
                decimal price = Convert.ToDecimal(selectedProduct["Price"]);
                int quantity = (int)numQuantity.Value;
                txtPrice.Text = price.ToString("0.00");
                txtItemTotal.Text = (price * quantity).ToString("0.00");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null || numQuantity.Value == 0)
            {
                MessageBox.Show("Please select a product and enter a valid quantity.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView selectedProduct = (DataRowView)cmbProducts.SelectedItem;
            int productId = Convert.ToInt32(selectedProduct["ProductID"]);
            string productName = selectedProduct["ProductName"].ToString();
            decimal price = Convert.ToDecimal(selectedProduct["Price"]);
            int quantity = (int)numQuantity.Value;
            decimal total = price * quantity;

            // Add the new item as a row in our DataTable
            billDt.Rows.Add(productId, productName, price, quantity, total);

            UpdateGrandTotal();
        }

        private void UpdateGrandTotal()
        {
            decimal grandTotal = 0;
            foreach (DataRow row in billDt.Rows)
            {
                grandTotal += Convert.ToDecimal(row["Total"]);
            }
            lblGrandTotal.Text = "₹ " + grandTotal.ToString("0.00");
        }

        private void btnFinalize_Click(object sender, EventArgs e)
        {
            SalesBLL bll = new SalesBLL();
            bool isSuccess = bll.SaveSaleTransaction(billDt);

            if (isSuccess)
            {
                MessageBox.Show("Sale finalized and saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Clear the bill for the next sale
                billDt.Rows.Clear();
                UpdateGrandTotal();
            }
            else
            {
                MessageBox.Show("Failed to finalize sale.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}