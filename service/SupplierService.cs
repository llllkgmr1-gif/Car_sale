using System;
using System.Data;
using System.Data.SqlClient;

namespace Car_sale.service
{
    public class SupplierService
    {
        clsGlobal global = new clsGlobal(); // connection to database

        public DataTable GetAllSupplier()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = global.connection(); // clsGlobal បើក connection ឱ្យ

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.GetAllSupplier", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                    }
                }
            }
            finally
            {
                conn.Close(); // បិទ (មិនមែន Dispose) ព្រោះ clsGlobal ប្រើ connection នេះឡើងវិញ
            }

            return dt; // កុំហៅ dt.Dispose() មុន return
        }

        public void Insert(int supplier_id, string supplier_name, string supplier_phone, string supplier_email, string supplier_city)
        {
            SqlConnection conn = global.connection();

            try
            {
                // ប្រើ conn ដដែល (មិនហៅ global.connection() ម្តងទៀតទេ)
                using (SqlCommand cmd = new SqlCommand("production.InsertSupplier", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@supplier_id", SqlDbType.Int).Value = supplier_id;
                    cmd.Parameters.Add("@supplier_name", SqlDbType.NVarChar, 100).Value = supplier_name;
                    cmd.Parameters.Add("@supplier_phone", SqlDbType.NVarChar, 20).Value = supplier_phone;
                    cmd.Parameters.Add("@supplier_email", SqlDbType.NVarChar, 100).Value = supplier_email;
                    cmd.Parameters.Add("@supplier_city", SqlDbType.NVarChar, 100).Value = supplier_city;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public void Update(int supplier_id, string supplier_name, string supplier_phone, string supplier_email, string supplier_city)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.UpdateSupplier", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure; // មុនជា Text ដែលខុស
                    cmd.Parameters.Add("@supplier_id", SqlDbType.Int).Value = supplier_id;
                    cmd.Parameters.Add("@supplier_name", SqlDbType.NVarChar, 100).Value = supplier_name;
                    cmd.Parameters.Add("@supplier_phone", SqlDbType.NVarChar, 20).Value = supplier_phone;
                    cmd.Parameters.Add("@supplier_email", SqlDbType.NVarChar, 100).Value = supplier_email;
                    cmd.Parameters.Add("@supplier_city", SqlDbType.NVarChar, 100).Value = supplier_city;
                    cmd.ExecuteNonQuery(); // មុនខ្វះបន្ទាត់នេះ ហើយហៅ cmd.Dispose() ជំនួស ដូច្នេះ Update មិនដែលដំណើរការ
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public void Delete(int supplier_id)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.DeleteSupplier", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@supplier_id", SqlDbType.Int).Value = supplier_id;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
