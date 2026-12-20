using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace Car_sale.service
{
    public class LoginService
    {
        clsGlobal global = new clsGlobal();
        public bool Login(string txtusername, string txtpassword)
        {
            bool result = false;
            try
            {
               SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "security.Login_User";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@username",SqlDbType.NVarChar,50).Value = txtusername;
                cmd.Parameters.Add("@password",SqlDbType.NVarChar,50).Value = txtpassword;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    result = true;
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return result;
        }
    }
}
