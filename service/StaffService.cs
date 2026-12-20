using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Car_sale.Forms.Model;

namespace Car_sale.service
{
    public class StaffService
    {
        clsGlobal global = new clsGlobal();

        public List<Staff> GetAllStaff()
        {
            List<Staff> staffs = new List<Staff>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staff_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Staff staff = MapStaff(dr);
                    staffs.Add(staff);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return staffs;
        }

        public List<Staff> GetStaffByStore(int storeId)
        {
            List<Staff> staffs = new List<Staff>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staff_GetByStore";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Staff staff = MapStaff(dr);
                    staffs.Add(staff);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return staffs;
        }

        public bool Insert(Staff staff)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staff_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@first_name", SqlDbType.VarChar, 50).Value = staff.FirstName;
                cmd.Parameters.Add("@last_name", SqlDbType.VarChar, 50).Value = staff.LastName;
                cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = staff.Email;
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 25).Value = string.IsNullOrWhiteSpace(staff.Phone) ? (object)DBNull.Value : staff.Phone;
                cmd.Parameters.Add("@active", SqlDbType.Bit).Value = staff.Active;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = staff.StoreId;
                cmd.Parameters.Add("@manager_id", SqlDbType.Int).Value = staff.ManagerId.HasValue ? (object)staff.ManagerId.Value : DBNull.Value;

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

        public bool Update(Staff staff)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staff_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = staff.StaffId;
                cmd.Parameters.Add("@first_name", SqlDbType.VarChar, 50).Value = staff.FirstName;
                cmd.Parameters.Add("@last_name", SqlDbType.VarChar, 50).Value = staff.LastName;
                cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = staff.Email;
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 25).Value = string.IsNullOrWhiteSpace(staff.Phone) ? (object)DBNull.Value : staff.Phone;
                cmd.Parameters.Add("@active", SqlDbType.Bit).Value = staff.Active;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = staff.StoreId;
                cmd.Parameters.Add("@manager_id", SqlDbType.Int).Value = staff.ManagerId.HasValue ? (object)staff.ManagerId.Value : DBNull.Value;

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

        public bool Delete(int staffId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staff_Delete";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = staffId;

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

        private Staff MapStaff(SqlDataReader dr)
        {
            Staff staff = new Staff();
            staff.StaffId = Convert.ToInt32(dr["staff_id"]);
            staff.FirstName = dr["first_name"].ToString();
            staff.LastName = dr["last_name"].ToString();
            staff.Email = dr["email"].ToString();
            staff.Phone = dr["phone"] == DBNull.Value ? "" : dr["phone"].ToString();
            staff.Active = Convert.ToBoolean(dr["active"]);
            staff.StoreId = Convert.ToInt32(dr["store_id"]);
            staff.ManagerId = dr["manager_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["manager_id"]);
            return staff;
        }
    }
}