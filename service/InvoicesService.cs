//using Car_sale.Forms.Model;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Car_sale.service
//{
//    public class InvoicesService
//    {
//        clsGlobal global = new clsGlobal();

//        public List<Order> GetAllOrder()
//        {
//            List<Order> orders = new List<Order>();
//            try
//            {
//                SqlCommand cmd = new SqlCommand();
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.CommandText = "sales.Order_GetAll";
//                cmd.Connection = global.connection();
//                SqlDataReader dr = cmd.ExecuteReader();
//                while (dr.Read())
//                {
//                    Order order = new Order();
//                    order.OrderId = Convert.ToInt32(dr["order_id"]);
//                    order.CustomerId = Convert.ToInt32(dr["customer_id"]);
//                    order.CustomerName = (dr["first_name"].ToString() + " " + dr["last_name"].ToString()).Trim();
//                    order.OrderStatus = dr["order_status"].ToString();
//                    order.OrderDate = Convert.ToDateTime(dr["order_date"]);
//                    order.StaffId = Convert.ToInt32(dr["staff_id"]);
//                    order.StaffName = (dr["staff_first_name"].ToString() + " " + dr["staff_last_name"].ToString()).Trim();
//                    order.StoreId = Convert.ToInt32(dr["store_id"]);
//                    order.StoreName = dr["store_name"].ToString();
//                    orders.Add(order);
//                }
//                dr.Close();
//                cmd.Dispose();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            return orders;
//        }

//        public bool Insert(Order order)
//        {
//            bool result = false;
//            try
//            {
//                SqlCommand cmd = new SqlCommand();
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.CommandText = "sales.Order_Insert";
//                cmd.Connection = global.connection();
//                cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;
//                cmd.Parameters.Add("@order_status", SqlDbType.VarChar, 20).Value = order.OrderStatus;
//                cmd.Parameters.Add("@order_date", SqlDbType.Date).Value = order.OrderDate;
//                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
//                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

//                cmd.ExecuteNonQuery();

//                cmd.Dispose();

//                result = true;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            return result;
//        }

//        public bool Update(Order order)
//        {
//            bool result = false;
//            try
//            {
//                SqlCommand cmd = new SqlCommand();
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.CommandText = "sales.Order_Update";
//                cmd.Connection = global.connection();
//                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = order.OrderId;
//                cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;
//                cmd.Parameters.Add("@order_status", SqlDbType.VarChar, 20).Value = order.OrderStatus;
//                cmd.Parameters.Add("@order_date", SqlDbType.Date).Value = order.OrderDate;
//                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
//                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

//                cmd.ExecuteNonQuery();

//                cmd.Dispose();

//                result = true;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            return result;
//        }

//        public bool Delete(int orderId)
//        {
//            bool result = false;
//            try
//            {
//                SqlCommand cmd = new SqlCommand();
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.CommandText = "sales.Order_Delete";
//                cmd.Connection = global.connection();
//                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;

//                cmd.ExecuteNonQuery();

//                cmd.Dispose();

//                result = true;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            return result;
//        }
//    }
//}
//}
