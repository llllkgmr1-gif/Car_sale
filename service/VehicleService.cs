using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Car_sale.Forms.Model;

namespace Car_sale.service
{
    public class VehicleService
    {
        public void MarkSold(SqlConnection connection, SqlTransaction transaction, int vehicleId, int storeId)
        {
            using (SqlCommand command = new SqlCommand("production.Vehicle_UpdateStatus", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = vehicleId;
                command.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                command.ExecuteNonQuery();
            }
        }
        private const string ConnectionString = @"Server=localhost;Database=CarSale;Trusted_Connection=True;";

        public DataTable GetProductsLookup()
        {
            return GetLookupTable(@"
                SELECT product_id,
                       CAST(product_id AS varchar(20)) + ' - ' + product_name AS display_text
                FROM production.products
                ORDER BY product_name");
        }

        public DataTable GetSuppliersLookup()
        {
            return GetLookupTable(@"
                SELECT supplier_id,
                       CAST(supplier_id AS varchar(20)) + ' - ' + supplier_name AS display_text
                FROM production.suppliers
                ORDER BY supplier_name");
        }

        public DataTable GetStoresLookup()
        {
            return GetLookupTable(@"
                SELECT store_id,
                       CAST(store_id AS varchar(20)) + ' - ' + store_name AS display_text
                FROM sales.stores
                ORDER BY store_name");
        }

        private DataTable GetLookupTable(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("VehicleService lookup error: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetAllVehicles()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT vehicle_id, product_id, supplier_id, store_id,
                           vin, engine_number, color, purchase_price, vehicle_status
                    FROM production.vehicles
                    ORDER BY vehicle_id", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("VehicleService.GetAllVehicles: " + ex.Message);
            }
            return dt;
        }

        public void Insert(Vehicle v)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO production.vehicles
                    (product_id, supplier_id, store_id, vin, engine_number, color, purchase_price, vehicle_status)
                VALUES
                    (@product_id, @supplier_id, @store_id, @vin, @engine_number, @color, @purchase_price, @vehicle_status)", conn))
            {
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = v.ProductID;
                cmd.Parameters.Add("@supplier_id", SqlDbType.Int).Value = v.SupplierID;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = v.StoreID;
                cmd.Parameters.Add("@vin", SqlDbType.VarChar, 50).Value = v.Vin;
                cmd.Parameters.Add("@engine_number", SqlDbType.VarChar, 50).Value = v.EngineNumber;
                cmd.Parameters.Add("@color", SqlDbType.VarChar, 30).Value = v.Color;
                cmd.Parameters.Add("@purchase_price", SqlDbType.Decimal).Value = v.PurchasePrice;
                cmd.Parameters.Add("@vehicle_status", SqlDbType.VarChar, 30).Value = v.VehicleStatus;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Vehicle v)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE production.vehicles
                SET product_id = @product_id,
                    supplier_id = @supplier_id,
                    store_id = @store_id,
                    vin = @vin,
                    engine_number = @engine_number,
                    color = @color,
                    purchase_price = @purchase_price,
                    vehicle_status = @vehicle_status
                WHERE vehicle_id = @vehicle_id", conn))
            {
                cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = v.VehicleID;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = v.ProductID;
                cmd.Parameters.Add("@supplier_id", SqlDbType.Int).Value = v.SupplierID;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = v.StoreID;
                cmd.Parameters.Add("@vin", SqlDbType.VarChar, 50).Value = v.Vin;
                cmd.Parameters.Add("@engine_number", SqlDbType.VarChar, 50).Value = v.EngineNumber;
                cmd.Parameters.Add("@color", SqlDbType.VarChar, 30).Value = v.Color;
                cmd.Parameters.Add("@purchase_price", SqlDbType.Decimal).Value = v.PurchasePrice;
                cmd.Parameters.Add("@vehicle_status", SqlDbType.VarChar, 30).Value = v.VehicleStatus;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int vehicleId)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM production.vehicles WHERE vehicle_id = @vehicle_id", conn))
            {
                cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = vehicleId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
