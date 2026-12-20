using Car_sale.Forms;
using System;
using System.Windows.Forms;

namespace Car_sale
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());   // ចាប់ផ្តើមពី LoginForm
        }
    }
}