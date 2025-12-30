using System;
using System.Data.SQLite;

namespace SalesManagmentSystem.DataAccess
{
    public class StatisticsDal
    {
        SqlConnector db = new SqlConnector();

        private string GetSingleValue(string query)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return (result == null || result == DBNull.Value) ? "0" : result.ToString()!;
                }
            }
        }

      
        public string GetTotalRevenue() => GetSingleValue("SELECT SUM(TotalAmount) FROM Sales");

        public string GetAverageBasketAmount() => GetSingleValue("SELECT AVG(TotalAmount) FROM Sales");

        public string GetTodayRevenue()
        {
            string start = DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss");
            string end = DateTime.Now.Date.AddDays(1).AddSeconds(-1).ToString("yyyy-MM-dd HH:mm:ss");
            return GetSingleValue($"SELECT SUM(TotalAmount) FROM Sales WHERE SaleDate BETWEEN '{start}' AND '{end}'");
        }

        public string GetMonthRevenue()
        {
            DateTime firstDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            string start = firstDay.ToString("yyyy-MM-dd HH:mm:ss");
            string end = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return GetSingleValue($"SELECT SUM(TotalAmount) FROM Sales WHERE SaleDate BETWEEN '{start}' AND '{end}'");
        }

        public string GetTotalStockValue() => GetSingleValue("SELECT SUM(StockQuantity * Price) FROM Products");


        public string GetTotalSalesCount() => GetSingleValue("SELECT COUNT(*) FROM Sales");

        public string GetTotalProductsSold() => GetSingleValue("SELECT SUM(Quantity) FROM SalesDetails");

        public string GetTotalStockQuantity() => GetSingleValue("SELECT SUM(StockQuantity) FROM Products");

        public string GetTotalCustomers() => GetSingleValue("SELECT COUNT(*) FROM Customers");

        public string GetCriticalStockCount() => GetSingleValue("SELECT COUNT(*) FROM Products WHERE StockQuantity < 10");



        public string GetBestSellingProduct()
        {
            string sql = @"SELECT p.ProductName FROM SalesDetails sd
                           JOIN Products p ON sd.ProductId = p.ProductId
                           GROUP BY sd.ProductId ORDER BY SUM(sd.Quantity) DESC LIMIT 1";
            string val = GetSingleValue(sql);
            return val == "0" ? "Yok" : val;
        }

        public string GetBestCategory()
        {
            string sql = @"SELECT c.CategoryName FROM SalesDetails sd
                           JOIN Products p ON sd.ProductId = p.ProductId
                           JOIN Categories c ON p.CategoryId = c.CategoryId
                           GROUP BY c.CategoryId ORDER BY SUM(sd.Quantity * sd.UnitPrice) DESC LIMIT 1";
            string val = GetSingleValue(sql);
            return val == "0" ? "Yok" : val;
        }

        public string GetBestCustomer()
        {
            string sql = @"SELECT c.CustomerName FROM Sales s
                           JOIN Customers c ON s.CustomerId = c.CustomerId
                           GROUP BY s.CustomerId ORDER BY SUM(s.TotalAmount) DESC LIMIT 1";
            string val = GetSingleValue(sql);
            return val == "0" ? "Yok" : val;
        }

        public string GetDeadStockCount()
        {
            return GetSingleValue("SELECT COUNT(*) FROM Products WHERE ProductId NOT IN (SELECT DISTINCT ProductId FROM SalesDetails)");
        }

        public string GetBusiestHour()
        {
            string sql = "SELECT strftime('%H', SaleDate) as Hour FROM Sales GROUP BY Hour ORDER BY COUNT(*) DESC LIMIT 1";
            string result = GetSingleValue(sql);
            return result != "0" ? result + ":00" : "Veri Yok";
        }
    }
}