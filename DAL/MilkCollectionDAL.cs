// DairyManagementSystem/DAL/MilkCollectionDAL.cs

using System;
using System.Data;
using System.Data.SqlClient;

namespace DairyManagementSystem.DAL
{
    public class MilkCollectionDAL
    {
        // Method to insert a new milk collection transaction
        public int InsertCollection(int farmerId, DateTime date, decimal fat, decimal quantity, decimal rate)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "INSERT INTO MilkCollection (FarmerID, CollectionDate, FatContent, QuantityLiters, RatePerLiter) VALUES (@FarmerID, @Date, @Fat, @Quantity, @Rate)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Fat", fat);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Rate", rate);

                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        // NEW METHOD: Generates a detailed report based on a date range and optional farmer filter
        public DataTable GenerateMilkCollectionReport(DateTime fromDate, DateTime toDate, int farmerId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"SELECT f.FarmerName, mc.CollectionDate, mc.FatContent, mc.QuantityLiters, mc.RatePerLiter, mc.TotalAmount 
                         FROM MilkCollection mc 
                         JOIN Farmers f ON mc.FarmerID = f.FarmerID 
                         WHERE mc.CollectionDate BETWEEN @FromDate AND @ToDate";

                // If a specific farmer is chosen (not "All Farmers"), add to the query
                if (farmerId != 0)
                {
                    query += " AND mc.FarmerID = @FarmerID";
                }

                query += " ORDER BY mc.CollectionDate, f.FarmerName"; // Sort the report

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Date);
                    if (farmerId != 0)
                    {
                        cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    }
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        // Method to get all collections for a specific date, joining with Farmers table to get names
        public DataTable GetCollectionsByDate(DateTime date)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"SELECT mc.CollectionID, f.FarmerName, mc.FatContent, mc.QuantityLiters, mc.RatePerLiter, mc.TotalAmount 
                                 FROM MilkCollection mc 
                                 JOIN Farmers f ON mc.FarmerID = f.FarmerID 
                                 WHERE mc.CollectionDate = @Date";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        // NEW METHOD: Gets the sum of Quantity and TotalAmount for a given date.
        // It returns a tuple with two decimal values.
        public (decimal TotalLiters, decimal TotalAmount) GetDailyCollectionTotal(DateTime date)
        {
            decimal totalLiters = 0;
            decimal totalAmount = 0;

            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT SUM(QuantityLiters), SUM(TotalAmount) FROM MilkCollection WHERE CollectionDate = @Date";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Check for DBNull in case there are no records for the day
                            if (reader[0] != DBNull.Value)
                            {
                                totalLiters = Convert.ToDecimal(reader[0]);
                            }
                            if (reader[1] != DBNull.Value)
                            {
                                totalAmount = Convert.ToDecimal(reader[1]);
                            }
                        }
                    }
                }
            }
            return (totalLiters, totalAmount);
        }
    }
}