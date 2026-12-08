using System.Collections.Generic;
using System.Data.SqlClient;
using project.Common;

namespace Project.Perfume
{
    class PerfumeRepository
    {
        public List<PerfumeModel> LoadPerfumes()
        {
            List<PerfumeModel> perfumes = new List<PerfumeModel>();
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Name, Price, Stock, Sold, Category FROM dbo.Perfumes ORDER BY Id", con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PerfumeModel p = new PerfumeModel(reader.GetString(1), reader.GetInt32(2),
                            reader.GetInt32(3), reader.GetInt32(4), reader.GetString(5));
                        p.Id = reader.GetInt32(0);
                        perfumes.Add(p);
                    }
                }
            }
            return perfumes;
        }

        public void SavePerfume(PerfumeModel p)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                string sql = "IF EXISTS (SELECT 1 FROM dbo.Perfumes WHERE Id=@Id) " +
                    "UPDATE dbo.Perfumes SET Name=@Name, Price=@Price, Stock=@Stock, Sold=@Sold, Category=@Category WHERE Id=@Id " +
                    "ELSE INSERT INTO dbo.Perfumes (Id, Name, Price, Stock, Sold, Category) VALUES (@Id,@Name,@Price,@Stock,@Sold,@Category)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Id", p.Id);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@Sold", p.Sold);
                cmd.Parameters.AddWithValue("@Category", p.Category);
                cmd.ExecuteNonQuery();
            }
        }

        public void SavePerfumes(List<PerfumeModel> perfumes)
        {
            foreach (PerfumeModel p in perfumes)
                SavePerfume(p);
        }

        public void DeletePerfume(int id)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Perfumes WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
