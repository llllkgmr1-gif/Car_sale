using System;
using System.Data;
using System.Data.SqlClient;

namespace Car_sale.service
{
    public class CategoryService
    {
        clsGlobal global = new clsGlobal(); // connection to database

        // ទាញ category ទាំងអស់មកដាក់ក្នុង DataTable
        public DataTable GetAllCategory()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = global.connection(); // clsGlobal បើក connection ឱ្យ

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.GetAllCategory", conn))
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

        public void Insert(string category_name)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.InsertCategory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@category_name", SqlDbType.NVarChar, 100).Value = category_name;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public void Update(string category_name, int category_id)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.UpdateCategory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = category_id;
                    cmd.Parameters.Add("@category_name", SqlDbType.NVarChar, 100).Value = category_name;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public void Delete(int category_id)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.DeleteCategory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = category_id;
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
