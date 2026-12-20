using System;
using System.Data;
using System.Data.SqlClient;

namespace Car_sale.service
{
    public class StoreService
    {
        private readonly string connectionString =
            @"Server=localhost;Database=CarSale;Trusted_Connection=True;";

        public DataTable GetAllStore()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT store_id, store_name, phone, city FROM sales.stores", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(dt);
            }

            return dt;
        }

        public void Insert(string storeName, string phone, string city)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO sales.stores (store_name, phone, city) VALUES (@StoreName, @Phone, @City)",
                conn))
            {
                cmd.Parameters.AddWithValue("@StoreName", storeName);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@City", city);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int id, string name, string phone, string city)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE sales.stores SET store_name = @Name, phone = @Phone, city = @City WHERE store_id = @ID",
                conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@City", city);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM sales.stores WHERE store_id = @ID",
                conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}