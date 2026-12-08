using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_test_1
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // Check the database before opening the login window.
                using (System.Data.SqlClient.SqlConnection con = project.Common.Database.GetConnection())
                {
                    con.Open();
                    System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(
                        "SELECT TOP 0 Id FROM dbo.Perfumes; SELECT TOP 0 Id FROM dbo.Customers; SELECT TOP 0 Id FROM dbo.Sales;", con);
                    cmd.ExecuteNonQuery();
                }
                bool again = true;
                while (again)
                {
                    using (var login = new LoginForm())
                    {
                        if (login.ShowDialog() != DialogResult.OK) break;
                        using (var main = new Form1(login.Role,login.UserName,login.CustomerId))
                        { Application.Run(main); again = main.LoggedOut; }
                    }
                }
            }
            catch (Exception ex) { project.Common.ErrorLogger.Log(ex,"Application startup"); MessageBox.Show("Application error: " + ex.Message + "\nCheck log.txt and database setup."); }
        }
    }
}
