using DairyManagementSystem.DAL;

namespace DairyManagementSystem.BLL
{
    public class ProductsBLL
    {
        // Method to save a new product
        public bool SaveProduct(string name, string unit, decimal price)
        {
            // Business Rule: Product name must not be empty and price must be positive.
            if (string.IsNullOrWhiteSpace(name) || price < 0)
            {
                return false;
            }

            ProductsDAL dal = new ProductsDAL();
            int result = dal.InsertProduct(name, unit, price);
            return result > 0;
        }

        // Method to update a product
        public bool UpdateProduct(int productId, string name, string unit, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name) || price < 0 || productId == 0)
            {
                return false;
            }

            ProductsDAL dal = new ProductsDAL();
            int result = dal.UpdateProduct(productId, name, unit, price);
            return result > 0;
        }

        // Method to delete a product
        public bool DeleteProduct(int productId)
        {
            if (productId == 0)
            {
                return false;
            }

            ProductsDAL dal = new ProductsDAL();
            int result = dal.DeleteProduct(productId);
            return result > 0;
        }
        // NEW METHOD: Gets the total product count from the DAL
        public int GetTotalProducts()
        {
            ProductsDAL dal = new ProductsDAL();
            return dal.GetTotalProducts();
        }
    }
}