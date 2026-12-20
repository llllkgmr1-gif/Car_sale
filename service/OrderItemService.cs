using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Car_sale.Forms.Model;
using Car_sale.Model;

namespace Car_sale.service
{
    public class OrderItemService
    {
        clsGlobal global = new clsGlobal();

        public List<OrderItem> GetAllOrderItem()
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    OrderItem orderItem = new OrderItem();
                    orderItem.OrderItemId = Convert.ToInt32(dr["order_item_id"]);
                    orderItem.OrderId = Convert.ToInt32(dr["order_id"]);
                    orderItem.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    
                    orderItem.ListPrice = Convert.ToDecimal(dr["list_price"]);
                    orderItem.quantity = Convert.ToInt32(dr["quantity"]);
                    orderItem.discount = Convert.ToDecimal(dr["discount"]);
                    orderItems.Add(orderItem);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return orderItems;
        }

        public bool Insert(OrderItem orderItem)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_item_id", SqlDbType.Int).Value = orderItem.OrderItemId;
                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = orderItem.OrderId;
                cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = orderItem.VehicleId;
                cmd.Parameters.Add("@list_price", SqlDbType.Decimal).Value = orderItem.ListPrice;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = orderItem.quantity;
                cmd.Parameters.Add("@discount", SqlDbType.Decimal).Value = orderItem.discount;

                cmd.ExecuteNonQuery();

                cmd.Dispose();

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return result;
        }

        public bool Update(OrderItem orderItem)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_item_id", SqlDbType.Int).Value = orderItem.OrderItemId;
                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = orderItem.OrderId;
                cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = orderItem.VehicleId;
                cmd.Parameters.Add("@list_price", SqlDbType.Decimal).Value = orderItem.ListPrice;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = orderItem.quantity;
                cmd.Parameters.Add("@discount", SqlDbType.Decimal).Value = orderItem.discount;

                cmd.ExecuteNonQuery();

                cmd.Dispose();

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return result;
        }

        public bool Delete(int orderItemId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Delete";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_item_id", SqlDbType.Int).Value = orderItemId;

                cmd.ExecuteNonQuery();

                cmd.Dispose();

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return result;
        }
    }
}