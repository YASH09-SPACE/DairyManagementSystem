// DairyManagementSystem/BLL/MilkCollectionBLL.cs

using DairyManagementSystem.DAL;
using System;
using System.Data;

namespace DairyManagementSystem.BLL
{
    public class MilkCollectionBLL
    {
        public bool SaveCollection(int farmerId, DateTime date, decimal fat, decimal quantity, decimal rate)
        {
            // Business Rule: Farmer must be selected, quantity and rate must be positive.
            if (farmerId == 0 || quantity <= 0 || rate <= 0)
            {
                return false;
            }

            MilkCollectionDAL dal = new MilkCollectionDAL();
            int result = dal.InsertCollection(farmerId, date, fat, quantity, rate);
            return result > 0;
        }

        // NEW METHOD: Gets the daily collection totals from the DAL
        public (decimal TotalLiters, decimal TotalAmount) GetDailyCollectionTotal(DateTime date)
        {
            MilkCollectionDAL dal = new MilkCollectionDAL();
            return dal.GetDailyCollectionTotal(date);
        }
        // NEW METHOD: Passes report generation request to the DAL
        public DataTable GenerateMilkCollectionReport(DateTime fromDate, DateTime toDate, int farmerId)
        {
            MilkCollectionDAL dal = new MilkCollectionDAL();
            return dal.GenerateMilkCollectionReport(fromDate, toDate, farmerId);
        }
    }
}