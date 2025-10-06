// DairyManagementSystem/DAL/SalesDAL.cs

using System;
using System.Data;
using System.Data.SqlClient;

namespace DairyManagementSystem.DAL
{
    public class SalesDAL
    {
        // Method to insert a single sale transaction item
        public int InsertSale(DateTime date, int productId, int quantity, decimal pricePerUnit)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "INSERT INTO Sales (SaleDate, ProductID, Quantity, PricePerUnit) VALUES (@Date, @ProductID, @Quantity, @Price)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Price", pricePerUnit);

                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Method to get the sum of TotalPrice for a given date for the dashboard
        public decimal GetDailySalesTotal(DateTime date)
        {
            decimal totalSales = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT SUM(TotalPrice) FROM Sales WHERE CONVERT(date, SaleDate) = @Date";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        totalSales = Convert.ToDecimal(result);
                    }
                }
            }
            return totalSales;
        }
        // NEW METHOD: Generates a sales report based on a date range
        public DataTable GenerateSalesReport(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"SELECT s.SaleDate, p.ProductName, s.Quantity, s.PricePerUnit, s.TotalPrice 
                         FROM Sales s 
                         JOIN Products p ON s.ProductID = p.ProductID 
                         WHERE CONVERT(date, s.SaleDate) BETWEEN @FromDate AND @ToDate 
                         ORDER BY s.SaleDate";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Date);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}