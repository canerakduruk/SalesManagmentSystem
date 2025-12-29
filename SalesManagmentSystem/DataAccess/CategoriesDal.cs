using System.Data;
using System.Data.SQLite;
using SalesManagmentSystem.Entities;

namespace SalesManagmentSystem.DataAccess
{
    public class CategoriesDal
    {
        SqlConnector db = new SqlConnector();

        public DataTable GetAll()
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "SELECT * FROM Categories ORDER BY CategoryName ASC";
                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Add(Category category)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "INSERT INTO Categories (CategoryName) VALUES (@name)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", category.CategoryName);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Category category)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "UPDATE Categories SET CategoryName = @name WHERE Categoryid = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", category.CategoryName);
                cmd.Parameters.AddWithValue("@id", category.CategoryId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                string sql = "DELETE FROM Categories WHERE Categoryid = @id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}