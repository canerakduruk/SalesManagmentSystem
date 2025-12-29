using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;

namespace SalesManagmentSystem.DataAccess
{
    class SqlConnector
    {
        public SQLiteConnection GetConnection()
        {
            SQLiteConnection conn = new SQLiteConnection("Data Source=MarketDb.db;Version=3;");

            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }
            return conn;
        }
    }
}
