using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Car_sale.service
{
    public class StockService
    {
        public void DecreaseForVehicle(SqlConnection connection, SqlTransaction transaction,
            int quantity, int vehicleId, int storeId)
        {
            using (SqlCommand command = new SqlCommand("production.Stock_UpdateStock", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                command.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = vehicleId;
                command.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                command.ExecuteNonQuery();
            }
        }
        private const string ConnectionString = @"Server=localhost;Database=CarSale;Trusted_Connection=True;";

        public DataTable GetAllStock()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT stock_id, store_id, quantity, product_id FROM production.stocks",
                    conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("StockService.GetAllStock: " + ex.Message);
            }
            return dt;
        }

        public void Insert(int storeId, int quantity, int productId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO production.stocks (store_id, quantity, product_id) VALUES (@store_id, @quantity, @product_id)",
                conn))
            {
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = productId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int stockId, int storeId, int quantity, int productId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE production.stocks
                  SET store_id = @store_id,
                      quantity = @quantity,
                      product_id = @product_id
                  WHERE stock_id = @stock_id",
                conn))
            {
                cmd.Parameters.Add("@stock_id", SqlDbType.Int).Value = stockId;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = productId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int stockId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM production.stocks WHERE stock_id = @stock_id",
                conn))
            {
                cmd.Parameters.Add("@stock_id", SqlDbType.Int).Value = stockId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
