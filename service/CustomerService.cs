using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Car_sale.Forms.Model;

namespace Car_sale.service
{
    public class CustomerService
    {
        clsGlobal global = new clsGlobal();

        public List<Customer> GetAllCustomer()
        {
            List<Customer> customers = new List<Customer>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customer_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Customer customer = new Customer();
                    customer.CustomerId = Convert.ToInt32(dr["customer_id"]);
                    customer.FirstName = dr["first_name"].ToString();
                    customer.LastName = dr["last_name"].ToString();
                    customer.Phone = dr["phone"] == DBNull.Value ? "" : dr["phone"].ToString();
                    customer.Email = dr["email"] == DBNull.Value ? "" : dr["email"].ToString();
                    customer.City = dr["city"] == DBNull.Value ? "" : dr["city"].ToString();
                    customers.Add(customer);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return customers;
        }

        public bool Insert(Customer customer)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customer_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@first_name", SqlDbType.VarChar, 50).Value = customer.FirstName;
                cmd.Parameters.Add("@last_name", SqlDbType.VarChar, 50).Value = customer.LastName;
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 25).Value = string.IsNullOrWhiteSpace(customer.Phone) ? (object)DBNull.Value : customer.Phone;
                cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = string.IsNullOrWhiteSpace(customer.Email) ? (object)DBNull.Value : customer.Email;
                cmd.Parameters.Add("@city", SqlDbType.VarChar, 50).Value = string.IsNullOrWhiteSpace(customer.City) ? (object)DBNull.Value : customer.City;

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

        public bool Update(Customer customer)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customer_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = customer.CustomerId;
                cmd.Parameters.Add("@first_name", SqlDbType.VarChar, 50).Value = customer.FirstName;
                cmd.Parameters.Add("@last_name", SqlDbType.VarChar, 50).Value = customer.LastName;
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 25).Value = string.IsNullOrWhiteSpace(customer.Phone) ? (object)DBNull.Value : customer.Phone;
                cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = string.IsNullOrWhiteSpace(customer.Email) ? (object)DBNull.Value : customer.Email;
                cmd.Parameters.Add("@city", SqlDbType.VarChar, 50).Value = string.IsNullOrWhiteSpace(customer.City) ? (object)DBNull.Value : customer.City;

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

        public bool Delete(int customerId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customer_Delete";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = customerId;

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