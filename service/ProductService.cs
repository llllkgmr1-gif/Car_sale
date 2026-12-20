using Car_sale.Forms.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Car_sale.service
{
    public class ProductService
    {
        clsGlobal global = new clsGlobal();

        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();
            try
            {
                using (SqlConnection conn = global.connection())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT p.product_id,
                           p.product_name,
                           p.brand_id,
                           b.brand_name,
                           p.category_id,
                           c.category_name,
                           p.model_year,
                           p.list_price
                    FROM production.products p
                    INNER JOIN production.brands b ON p.brand_id = b.brand_id
                    INNER JOIN production.categories c ON p.category_id = c.category_id", conn))
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            products.Add(new Product
                            {
                                ProductID = Convert.ToInt32(dr["product_id"]),
                                ProductName = dr["product_name"].ToString(),
                                BrandID = Convert.ToInt32(dr["brand_id"]),
                                BrandName = dr["brand_name"].ToString(),
                                CategoryID = Convert.ToInt32(dr["category_id"]),
                                CategoryName = dr["category_name"].ToString(),
                                Model_year = Convert.ToInt32(dr["model_year"]),
                                List_price = Convert.ToDecimal(dr["list_price"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ProductService.GetAll: " + ex.Message);
            }
            return products;
        }

        public bool insert(Product product)
        {
            const string connectionString = @"Server=localhost;Database=CarSale;Trusted_Connection=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(@"
            INSERT INTO production.products (product_name, brand_id, category_id, model_year, list_price)
            VALUES (@product_name, @brand_id, @category_id, @model_year, @list_price)", conn))
                {
                    cmd.Parameters.Add("@product_name", SqlDbType.NVarChar, 150).Value = product.ProductName;
                    cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = product.BrandID;
                    cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = product.CategoryID;
                    cmd.Parameters.Add("@model_year", SqlDbType.Int).Value = product.Model_year;
                    cmd.Parameters.Add("@list_price", SqlDbType.Decimal).Value = product.List_price;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ProductService.Insert: " + ex.Message);
                return false;
            }
        }

        public bool update(Product product)
        {
            try
            {
                using (SqlConnection conn = global.connection())
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE production.products
                    SET product_name = @product_name,
                        brand_id = @brand_id,
                        category_id = @category_id,
                        model_year = @model_year,
                        list_price = @list_price
                    WHERE product_id = @product_id", conn))
                {
                    cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = product.ProductID;
                    cmd.Parameters.Add("@product_name", SqlDbType.NVarChar, 150).Value = product.ProductName;
                    cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = product.BrandID;
                    cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = product.CategoryID;
                    cmd.Parameters.Add("@model_year", SqlDbType.Int).Value = product.Model_year;
                    cmd.Parameters.Add("@list_price", SqlDbType.Decimal).Value = product.List_price;

                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ProductService.Update: " + ex.Message);
                return false;
            }
        }

        public bool delete(Product product)
        {
            try
            {
                using (SqlConnection conn = global.connection())
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM production.products WHERE product_id = @product_id", conn))
                {
                    cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = product.ProductID;

                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ProductService.delete: " + ex.Message);
                return false;
            }
        }
    }
}