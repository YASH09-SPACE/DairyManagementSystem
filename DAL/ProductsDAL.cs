using System.Data;
using System.Data.SqlClient;

namespace DairyManagementSystem.DAL
{
    public class ProductsDAL
    {
        // Method to retrieve all products from the database
        public DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT ProductID, ProductName, Unit, Price FROM Products", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        // NEW METHOD: Gets ProductID, ProductName, and Price for the sales form
        public DataTable GetProductsForComboBox()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT ProductID, ProductName, Price FROM Products", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Method to insert a new product into the database
        public int InsertProduct(string name, string unit, decimal price)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "INSERT INTO Products (ProductName, Unit, Price) VALUES (@Name, @Unit, @Price)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Unit", unit);
                    cmd.Parameters.AddWithValue("@Price", price);

                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Method to update an existing product
        public int UpdateProduct(int productId, string name, string unit, decimal price)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "UPDATE Products SET ProductName = @Name, Unit = @Unit, Price = @Price WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Unit", unit);
                    cmd.Parameters.AddWithValue("@Price", price);

                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Method to delete a product from the database
        // For products, a hard delete is often acceptable.
        public int DeleteProduct(int productId)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "DELETE FROM Products WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        // NEW METHOD: Gets the total count of products
        public int GetTotalProducts()
        {
            int total = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Products";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }
    }
}