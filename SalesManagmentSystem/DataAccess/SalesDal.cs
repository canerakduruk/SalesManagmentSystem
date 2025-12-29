using System;
using System.Collections.Generic;
using System.Data.SQLite;
using SalesManagmentSystem.Entities;

namespace SalesManagmentSystem.DataAccess
{
    public class SalesDal
    {
        SqlConnector db = new SqlConnector();

        public bool ProcessSale(List<BasketItem> basket, decimal totalAmount, int? customerId)
        {
            using (SQLiteConnection conn = db.GetConnection())
            {
                using (SQLiteTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string dateStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        string sqlSale = "INSERT INTO Sales (SaleDate, TotalAmount, CustomerId) VALUES (@date, @total, @cid)";

                        using (SQLiteCommand cmdSale = new SQLiteCommand(sqlSale, conn))
                        {
                            cmdSale.Parameters.AddWithValue("@date", dateStr);
                            cmdSale.Parameters.AddWithValue("@total", totalAmount);

                            if (customerId.HasValue)
                            {
                                cmdSale.Parameters.AddWithValue("@cid", customerId.Value);
                            }
                            else
                            {
                                cmdSale.Parameters.AddWithValue("@cid", DBNull.Value);
                            }

                            cmdSale.ExecuteNonQuery();
                        }

                        string sqlGetId = "SELECT last_insert_rowid()";
                        int salesId = 0;
                        using (SQLiteCommand cmdId = new SQLiteCommand(sqlGetId, conn))
                        {
                            salesId = Convert.ToInt32(cmdId.ExecuteScalar());
                        }

                        foreach (var item in basket)
                        {
                            string sqlDetail = @"INSERT INTO SalesDetails 
                                                (SaleId, ProductId, UnitPrice, Quantity) 
                                                VALUES (@sid, @pid, @price, @qty)";

                            using (SQLiteCommand cmdDetail = new SQLiteCommand(sqlDetail, conn))
                            {
                                cmdDetail.Parameters.AddWithValue("@sid", salesId);
                                cmdDetail.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdDetail.Parameters.AddWithValue("@price", item.UnitPrice);
                                cmdDetail.Parameters.AddWithValue("@qty", item.Quantity);
                                cmdDetail.ExecuteNonQuery();
                            }

                            string sqlStock = "UPDATE Products SET StockQuantity = StockQuantity - @qty WHERE ProductId = @pid";
                            using (SQLiteCommand cmdStock = new SQLiteCommand(sqlStock, conn))
                            {
                                cmdStock.Parameters.AddWithValue("@qty", item.Quantity);
                                cmdStock.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdStock.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}