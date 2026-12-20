using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Car_sale
{
    public class clsGlobal
    {
        //sql server auth
        SqlConnection conn = new SqlConnection(
    @"Data Source=localhost;Initial Catalog=CarSale;Integrated Security=True");
        //window auth
        SqlConnection connx = new SqlConnection(
            @"Data Source=localhost;Initial Catalog=CarSale;Integrated Security=True");
        //sql server auth
        public SqlConnection connection()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            return conn;
        }
        //window auth
        public SqlConnection connectionx()
        {
            if (connx.State == ConnectionState.Closed)
            {
                connx.Open();
            }
            return connx;
        }

    }
}
