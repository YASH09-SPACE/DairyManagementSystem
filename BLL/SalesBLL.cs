// DairyManagementSystem/BLL/SalesBLL.cs

using DairyManagementSystem.DAL;
using System;
using System.Data;

namespace DairyManagementSystem.BLL
{
    public class SalesBLL
    {
        // Method to save an entire sales transaction (bill)
        public bool SaveSaleTransaction(DataTable bill)
        {
            // Business Rule: The bill must contain at least one item.
            if (bill.Rows.Count == 0)
            {
                return false;
            }

            SalesDAL dal = new SalesDAL();
            DateTime saleDate = DateTime.Now;
            bool allSuccess = true;

            // Loop through each item in the bill and save it
            foreach (DataRow row in bill.Rows)
            {
                int productId = Convert.ToInt32(row["ProductID"]);
                int quantity = Convert.ToInt32(row["Quantity"]);
                decimal price = Convert.ToDecimal(row["Price"]);

                int result = dal.InsertSale(saleDate, productId, quantity, price);
                if (result == 0)
                {
                    allSuccess = false; // If any item fails to save, mark the transaction as failed
                }
            }
            return allSuccess;
        }

        // Method to get daily sales total for the dashboard
        public decimal GetDailySalesTotal(DateTime date)
        {
            SalesDAL dal = new SalesDAL();
            return dal.GetDailySalesTotal(date);
        }
        // NEW METHOD: Passes sales report generation request to the DAL
        public DataTable GenerateSalesReport(DateTime fromDate, DateTime toDate)
        {
            SalesDAL dal = new SalesDAL();
            return dal.GenerateSalesReport(fromDate, toDate);
        }
    }
}