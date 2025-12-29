using System;
using System.Data;
using System.Data.SQLite;

namespace SalesManagmentSystem.DataAccess
{
    public class SalesHistoryDal
    {
        SqlConnector db = new SqlConnector();

        public DataTable GetSalesHistoryByDate(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();

            using (SQLiteConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT 
                        s.SaleId as 'Fiş No',
                        s.SaleDate as 'Tarih',
                        p.ProductName as 'Ürün Adı', 
                        sd.UnitPrice as 'Satış Fiyatı',
                        sd.Quantity as 'Adet',
                        (sd.UnitPrice * sd.Quantity) as 'Toplam Tutar'
                    FROM SalesDetails sd
                    JOIN Sales s ON s.SaleId = sd.SaleId
                    JOIN Products p ON sd.ProductId = p.ProductId
                    WHERE s.SaleDate BETWEEN @d1 AND @d2
                    ORDER BY s.SaleDate DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@d1", startDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@d2", endDate.ToString("yyyy-MM-dd HH:mm:ss"));

                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}