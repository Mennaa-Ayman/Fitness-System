using System;
using System.Windows.Forms;
using FitnessCenterApp.DAL;
using Microsoft.Data.SqlClient;

namespace FitnessCenterApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!TestDatabase())
            {
                MessageBox.Show(
                    "Database connection failed or required tables are missing.\n\n" +
                    "Please ensure:\n" +
                    "1. SQL Server is running.\n" +
                    "2. FITNESS_DB_CONNECTION_STRING is set, or the fallback connection string in DatabaseConnection.cs matches your SQL Server instance.\n" +
                    "3. The database 'FitnessCenterDB' exists with all tables.\n\n" +
                    "If you are using Docker, start the SQL Server container first with 'docker compose up -d'.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }

        private static bool TestDatabase()
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                // Check for MEMBERSHIP table existence
                using var cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MEMBERSHIP'", conn);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}