using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Car_sale.Model;
using Car_sale.Forms.Model;

namespace Car_sale.service
{
    public class OrderCatalogService
    {
        private List<T> Read<T>(string sql, Func<SqlDataReader, T> map,
            params SqlParameter[] parameters)
        {
            var result = new List<T>();
            using (SqlConnection connection = new clsGlobal().connection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                        result.Add(map(reader));
            }
            return result;
        }

        private static SqlParameter Id(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        public List<Brand> GetBrands(int storeId)
        {
            return Read(@"SELECT DISTINCT b.brand_id, b.brand_name
                FROM production.vehicles s
                JOIN production.products p ON p.product_id = s.product_id
                JOIN production.brands b ON b.brand_id = p.brand_id
                WHERE s.store_id = @store_id
                  AND UPPER(LTRIM(RTRIM(s.vehicle_status))) = 'AVAILABLE' ORDER BY b.brand_name",
                r => new Brand { brand_id = Convert.ToInt32(r["brand_id"]),
                    brand_name = r["brand_name"].ToString() }, Id("@store_id", storeId));
        }

        public List<Category> GetCategories(int storeId, int brandId)
        {
            return Read(@"SELECT DISTINCT c.category_id, c.category_name
                FROM production.vehicles s
                JOIN production.products p ON p.product_id = s.product_id
                JOIN production.categories c ON c.category_id = p.category_id
                WHERE s.store_id = @store_id AND p.brand_id = @brand_id
                  AND UPPER(LTRIM(RTRIM(s.vehicle_status))) = 'AVAILABLE'
                ORDER BY c.category_name",
                r => new Category { CategoryId = Convert.ToInt32(r["category_id"]),
                    CategoryName = r["category_name"].ToString() },
                Id("@store_id", storeId), Id("@brand_id", brandId));
        }

        public List<Product> GetProducts(int storeId, int brandId, int categoryId)
        {
            return Read(@"SELECT DISTINCT p.product_id, p.product_name
                FROM production.vehicles s
                JOIN production.products p ON p.product_id = s.product_id
                WHERE s.store_id = @store_id AND p.brand_id = @brand_id
                  AND p.category_id = @category_id
                  AND UPPER(LTRIM(RTRIM(s.vehicle_status))) = 'AVAILABLE' ORDER BY p.product_name",
                r => new Product { ProductID = Convert.ToInt32(r["product_id"]),
                    ProductName = r["product_name"].ToString() },
                Id("@store_id", storeId), Id("@brand_id", brandId), Id("@category_id", categoryId));
        }

        public List<Vehicle> GetVehicles(int storeId, int productId)
        {
            return Read(@"SELECT v.vehicle_id, v.product_id, p.product_name,
                    v.vin, v.engine_number, v.color, v.purchase_price
                FROM production.vehicles v
                JOIN production.products p ON p.product_id = v.product_id
                WHERE v.store_id = @store_id AND v.product_id = @product_id
                  AND UPPER(LTRIM(RTRIM(v.vehicle_status))) = 'AVAILABLE' ORDER BY v.vehicle_id",
                r => new Vehicle {
                    VehicleID = Convert.ToInt32(r["vehicle_id"]),
                    ProductID = Convert.ToInt32(r["product_id"]),
                    ProductName = r["product_name"].ToString(),
                    Vin = r["vin"].ToString(), EngineNumber = r["engine_number"].ToString(),
                    Color = r["color"].ToString(), PurchasePrice = Convert.ToDecimal(r["purchase_price"]),
                    StoreID = storeId, VehicleStatus = "Available"
                }, Id("@store_id", storeId), Id("@product_id", productId));
        }
    }
}
