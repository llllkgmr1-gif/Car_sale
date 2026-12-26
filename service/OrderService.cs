using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Car_sale.Forms.Model;
using Car_sale.Model;

namespace Car_sale.service
{
    public class OrderService
    {
        clsGlobal global = new clsGlobal();

        public int SaveOrder(Order order, Customer customer, List<OrderItem> items)
        {
            if (items == null || items.Count == 0)
                throw new InvalidOperationException("Cart is empty.");

            using (SqlConnection connection = new clsGlobal().connection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    if (customer != null)
                    {
                        using (SqlCommand cmd = Procedure("sales.Customer_Insert", connection, transaction))
                        {
                            cmd.Parameters.Add("@first_name", SqlDbType.VarChar, 50).Value = customer.FirstName;
                            cmd.Parameters.Add("@last_name", SqlDbType.VarChar, 50).Value = customer.LastName;
                            cmd.Parameters.Add("@phone", SqlDbType.VarChar, 25).Value = DbText(customer.Phone);
                            cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = DbText(customer.Email);
                            cmd.Parameters.Add("@city", SqlDbType.VarChar, 50).Value = DbText(customer.City);
                            order.CustomerId = ReadId(cmd);
                        }
                    }

                    int orderId;
                    using (SqlCommand cmd = Procedure("sales.Order_Insert", connection, transaction))
                    {
                        cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;
                        cmd.Parameters.Add("@order_status", SqlDbType.VarChar, 20).Value = order.OrderStatus;
                        cmd.Parameters.Add("@order_date", SqlDbType.Date).Value = order.OrderDate;
                        cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
                        cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;
                        orderId = ReadId(cmd);
                    }

                    int itemId = 0;
                    foreach (OrderItem item in items)
                    {
                        if (item.VehicleId <= 0 || item.quantity != 1)
                            throw new InvalidOperationException("Each vehicle must have quantity 1.");

                        new VehicleService().MarkSold(connection, transaction, item.VehicleId, order.StoreId);
                        new StockService().DecreaseForVehicle(connection, transaction, item.quantity, item.VehicleId, order.StoreId);

                        using (SqlCommand cmd = Procedure("sales.OrderItem_Insert", connection, transaction))
                        {
                            cmd.Parameters.Add("@order_item_id", SqlDbType.Int).Value = ++itemId;
                            cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;
                            cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = item.VehicleId;
                            cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = item.quantity;
                            SqlParameter price = cmd.Parameters.Add("@list_price", SqlDbType.Decimal);
                            price.Precision = 12;
                            price.Scale = 2;
                            price.Value = item.ListPrice;
                            SqlParameter discount = cmd.Parameters.Add("@discount", SqlDbType.Decimal);
                            discount.Precision = 12;
                            discount.Scale = 2;
                            discount.Value = item.discount;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    return orderId;
                }
                catch
                {
                    if (transaction.Connection != null)
                        transaction.Rollback();
                    throw;
                }
            }
        }

        private static SqlCommand Procedure(string name, SqlConnection connection, SqlTransaction transaction)
        {
            return new SqlCommand(name, connection, transaction) { CommandType = CommandType.StoredProcedure };
        }

        private static object DbText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value;
        }

        private static int ReadId(SqlCommand command)
        {
            object value = command.ExecuteScalar();
            if (value == null || value == DBNull.Value || Convert.ToInt32(value) <= 0)
                throw new InvalidOperationException(command.CommandText + " must return the inserted ID.");
            return Convert.ToInt32(value);
        }

        public List<Order> GetAllOrder()
        {
            List<Order> orders = new List<Order>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Order order = new Order();
                    order.OrderId = Convert.ToInt32(dr["order_id"]);
                    order.CustomerId = Convert.ToInt32(dr["customer_id"]);
                    order.CustomerName = (dr["first_name"].ToString() + " " + dr["last_name"].ToString()).Trim();
                    order.OrderStatus = dr["order_status"].ToString();
                    order.OrderDate = Convert.ToDateTime(dr["order_date"]);
                    order.StaffId = Convert.ToInt32(dr["staff_id"]);
                    order.StaffName = (dr["staff_first_name"].ToString() + " " + dr["staff_last_name"].ToString()).Trim();
                    order.StoreId = Convert.ToInt32(dr["store_id"]);
                    order.StoreName = dr["store_name"].ToString();
                    orders.Add(order);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return orders;
        }

        public bool Insert(Order order)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;
                cmd.Parameters.Add("@order_status", SqlDbType.VarChar, 20).Value = order.OrderStatus;
                cmd.Parameters.Add("@order_date", SqlDbType.Date).Value = order.OrderDate;
                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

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

        public bool Update(Order order)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = order.OrderId;
                cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;
                cmd.Parameters.Add("@order_status", SqlDbType.VarChar, 20).Value = order.OrderStatus;
                cmd.Parameters.Add("@order_date", SqlDbType.Date).Value = order.OrderDate;
                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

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

        public bool Delete(int orderId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Delete";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;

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
