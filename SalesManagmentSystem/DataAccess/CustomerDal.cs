using SalesManagmentSystem.Entities;
using System.Data;
using System.Data.SQLite;

namespace SalesManagmentSystem.DataAccess
{
    public class CustomerDal
    {
        SqlConnector db = new SqlConnector();

        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = db.GetConnection())
            {
                // Müşterileri isme göre sıralı getir
                string sql = "SELECT * FROM Customers ORDER BY CustomerName ASC";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public void Add(Customer customer)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "INSERT INTO Customers (CustomerName) VALUES (@name)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", customer.CustomerName);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Customer customer)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "UPDATE Customers SET CustomerName = @name WHERE CustomerId = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", customer.CustomerName);
                cmd.Parameters.AddWithValue("@id", customer.CustomerId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "DELETE FROM Customers WHERE CustomerId = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}