using DairyManagementSystem.DAL; // We need to access the DAL

namespace DairyManagementSystem.BLL
{
    public class FarmersBLL
    {
        // This method will handle the logic for saving a farmer
        public bool SaveFarmer(string name, string contact, string address)
        {
            // Business Rule: Farmer name cannot be empty.
            if (string.IsNullOrWhiteSpace(name))
            {
                // If the name is empty, the operation fails.
                return false;
            }

            // If validation passes, create an instance of the DAL to do the database work
            FarmersDAL dal = new FarmersDAL();
            int result = dal.InsertFarmer(name, contact, address);

            // The insert was successful if 1 row was affected.
            return result > 0;
        }
        public int GetTotalFarmers()
        {
            FarmersDAL dal = new FarmersDAL();
            return dal.GetTotalFarmers();
        }
        // NEW: Method to handle the logic for updating a farmer
        public bool UpdateFarmer(int farmerId, string name, string contact, string address)
        {
            // Business Rule: Farmer name cannot be empty, and ID must be valid.
            if (string.IsNullOrWhiteSpace(name) || farmerId == 0)
            {
                return false;
            }

            FarmersDAL dal = new FarmersDAL();
            int result = dal.UpdateFarmer(farmerId, name, contact, address);
            return result > 0;
        }

        // NEW: Method to handle the logic for deleting a farmer
        public bool DeleteFarmer(int farmerId)
        {
            // Business Rule: ID must be valid.
            if (farmerId == 0)
            {
                return false;
            }

            FarmersDAL dal = new FarmersDAL();
            int result = dal.DeleteFarmer(farmerId);
            return result > 0;
        }
    }
}