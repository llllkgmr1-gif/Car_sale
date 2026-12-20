using Car_sale.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Car_sale.service
{
    public class BrandService
    {
        clsGlobal global = new clsGlobal(); // connection to database

        // ទាញ brand ទាំងអស់មកដាក់ក្នុង DataTable
        public DataTable GetAllBrand()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = global.connection(); // clsGlobal បើក connection ឱ្យ

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.GetAllBrand", conn))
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
        public List<Brand> GetBrandByStore(int store_id)
        {
            List<Brand> brands = new List<Brand>();
            SqlConnection conn = global.connection();
            try
            {
                using (SqlCommand cmd = new SqlCommand("production.GetAllBrand", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Brand brand = new Brand();
                            brand.brand_id = Convert.ToInt32(dr["brand_id"]);
                            brand.brand_name = dr["brand_name"].ToString();
                            brands.Add(brand);
                        }
                    }
                }
            }
            finally
            {
                conn.Close();
            }
            return brands;
        }

        public void Insert(string brand_name)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.InsertBrand", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@brand_name", SqlDbType.NVarChar, 100).Value = brand_name;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public void Update(string brand_name, int brand_id)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.UpdateBrand", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brand_id;
                    cmd.Parameters.Add("@brand_name", SqlDbType.NVarChar, 100).Value = brand_name; // ខ្វះនៅកូដចាស់
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                conn.Close();
            }
        }

        public void Delete(int brand_id)
        {
            SqlConnection conn = global.connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand("production.DeleteBrand", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brand_id;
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
