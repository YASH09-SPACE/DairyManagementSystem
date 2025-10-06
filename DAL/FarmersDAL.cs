using System.Data;
using System.Data.SqlClient;

namespace DairyManagementSystem.DAL
{
    public class FarmersDAL
    {
        // Method to retrieve all farmers from the database (from Phase 2)
        public DataTable GetAllFarmers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT FarmerID, FarmerName, Contact, Address FROM Farmers WHERE IsActive = 1", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        // Add this new method to your FarmersDAL class
        public int GetTotalFarmers()
        {
            int total = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Farmers WHERE IsActive = 1";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    // ExecuteScalar is used to get a single value from a query
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }
        // NEW METHOD: Gets only FarmerID and FarmerName for dropdown lists (ComboBoxes)
        public DataTable GetFarmersForComboBox()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT FarmerID, FarmerName FROM Farmers WHERE IsActive = 1", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // NEW: Method to insert a new farmer into the database
        public int InsertFarmer(string name, string contact, string address)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Farmers (FarmerName, Contact, Address) VALUES (@FarmerName, @Contact, @Address)", con))
                {
                    // Use parameters to prevent SQL Injection
                    cmd.Parameters.AddWithValue("@FarmerName", name);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@Address", address);

                    con.Open();
                    // ExecuteNonQuery returns the number of rows affected.
                    // For an INSERT, this should be 1 if it's successful.
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        public int UpdateFarmer(int farmerId, string name, string contact, string address)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "UPDATE Farmers SET FarmerName = @FarmerName, Contact = @Contact, Address = @Address WHERE FarmerID = @FarmerID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    cmd.Parameters.AddWithValue("@FarmerName", name);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@Address", address);

                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // NEW: Method to "soft delete" a farmer by marking them as inactive
        public int DeleteFarmer(int farmerId)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "UPDATE Farmers SET IsActive = 0 WHERE FarmerID = @FarmerID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FarmerID", farmerId);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}