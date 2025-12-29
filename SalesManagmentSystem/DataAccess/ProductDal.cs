using SalesManagmentSystem.Entities;
using System;
using System.Data;
using System.Data.SQLite;

namespace SalesManagmentSystem.DataAccess
{
    public class ProductDal
    {
        SqlConnector db = new SqlConnector();

        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = @"
                    SELECT 
                        p.ProductId, 
                        p.Barcode, 
                        p.ProductName, 
                        c.CategoryName,  -- Kullanıcı bunu görsün
                        p.Price, 
                        p.StockQuantity,
                        p.CategoryId     -- Güncelleme yaparken seçili getirmek için bu da lazım
                    FROM Products p
                    LEFT JOIN Categories c ON p.CategoryId = c.Categoryid";

                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }
        public DataTable GetProductsByCategoryId(int categoryId)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "SELECT * FROM Products WHERE CategoryId = @catId";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@catId", categoryId);
                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public void Add(Product product)
        {
            string query = "INSERT INTO Products (Barcode, ProductName, CategoryId, Price, StockQuantity) VALUES (@p1,@p2,@p3,@p4,@p5)";

            using (SQLiteConnection conn = db.GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, conn);

                cmd.Parameters.AddWithValue("@p1", product.BarcodeNo);
                cmd.Parameters.AddWithValue("@p2", product.ProductName);
                cmd.Parameters.AddWithValue("@p3", product.CategoryId); 
                cmd.Parameters.AddWithValue("@p4", product.Price);
                cmd.Parameters.AddWithValue("@p5", product.StockQuantity);

                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Product product)
        {
            string query = "UPDATE Products SET Barcode=@p1, ProductName=@p2, CategoryId=@p3, Price=@p4, StockQuantity=@p5 WHERE ProductId=@id";

            using (SQLiteConnection conn = db.GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, conn);

                cmd.Parameters.AddWithValue("@p1", product.BarcodeNo);
                cmd.Parameters.AddWithValue("@p2", product.ProductName);
                cmd.Parameters.AddWithValue("@p3", product.CategoryId); 
                cmd.Parameters.AddWithValue("@p4", product.Price);
                cmd.Parameters.AddWithValue("@p5", product.StockQuantity);
                cmd.Parameters.AddWithValue("@id", product.ProductId);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM Products WHERE ProductId=@id";

            using (SQLiteConnection conn = db.GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}