using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using project.Common;

namespace Project.Sale
{
    class SaleRepository
    {
        public List<SaleModel> LoadSales()
        {
            List<SaleModel> sales = new List<SaleModel>();
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                string sql = "SELECT Id, CustomerId, CustomerName, PerfumeId, PerfumeName, Category, Price, Quantity, TotalBill, SaleDate FROM dbo.Sales ORDER BY Id";
                SqlCommand cmd = new SqlCommand(sql, con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SaleModel sale = new SaleModel(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2),
                            reader.GetInt32(3), reader.GetString(4), reader.GetString(5), reader.GetInt32(6),
                            reader.GetInt32(7), reader.GetInt64(8), reader.GetDateTime(9).ToString("yyyy-MM-dd HH:mm:ss"));
                        sales.Add(sale);
                    }
                }
            }
            return sales;
        }

        public void SaveSale(SaleModel sale)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                // A transaction saves stock and the sale together, or neither.
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    SqlCommand stock = new SqlCommand(
                        "UPDATE dbo.Perfumes SET Stock=Stock-@Quantity, Sold=Sold+@Quantity WHERE Id=@Id AND Stock>=@Quantity", con, transaction);
                    stock.Parameters.AddWithValue("@Id", sale.PerfumeId);
                    stock.Parameters.AddWithValue("@Quantity", sale.Quantity);
                    if (stock.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Insufficient stock or missing perfume.");

                    string sql = "INSERT INTO dbo.Sales (Id, CustomerId, CustomerName, PerfumeId, PerfumeName, Category, Price, Quantity, TotalBill, SaleDate) " +
                        "VALUES (@Id,@CustomerId,@CustomerName,@PerfumeId,@PerfumeName,@Category,@Price,@Quantity,@TotalBill,@SaleDate)";
                    SqlCommand cmd = new SqlCommand(sql, con, transaction);
                    cmd.Parameters.AddWithValue("@Id", sale.Id);
                    cmd.Parameters.AddWithValue("@CustomerId", sale.CustomerId);
                    cmd.Parameters.AddWithValue("@CustomerName", sale.CustomerName);
                    cmd.Parameters.AddWithValue("@PerfumeId", sale.PerfumeId);
                    cmd.Parameters.AddWithValue("@PerfumeName", sale.PerfumeName);
                    cmd.Parameters.AddWithValue("@Category", sale.Category);
                    cmd.Parameters.AddWithValue("@Price", sale.Price);
                    cmd.Parameters.AddWithValue("@Quantity", sale.Quantity);
                    cmd.Parameters.AddWithValue("@TotalBill", sale.TotalBill);
                    cmd.Parameters.AddWithValue("@SaleDate", DateTime.ParseExact(sale.Date, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
