using System.Collections.Generic;
using System.Data.SqlClient;
using project.Common;

namespace Project.Customer
{
    class CustomerRepository
    {
        public List<CustomerModel> LoadCustomers()
        {
            List<CustomerModel> customers = new List<CustomerModel>();
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Id, Name FROM dbo.Customers ORDER BY Id", con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        customers.Add(new CustomerModel(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            return customers;
        }

        public void SaveCustomer(CustomerModel customer)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO dbo.Customers (Id, Name) VALUES (@Id,@Name)", con);
                cmd.Parameters.AddWithValue("@Id", customer.Id);
                cmd.Parameters.AddWithValue("@Name", customer.Name);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
