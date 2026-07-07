using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FitnessCenterApp.DAL
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString = ResolveConnectionString();

        private static string ResolveConnectionString()
        {
            var overrideConnectionString = Environment.GetEnvironmentVariable("FITNESS_DB_CONNECTION_STRING");

            if (!string.IsNullOrWhiteSpace(overrideConnectionString))
                return overrideConnectionString;

            return "Data Source=.;Initial Catalog=FitnessCenterDB;Integrated Security=True;Trust Server Certificate=True";
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable ExecuteDataTable(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            using var adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteScalar();
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Connection failed: " + ex.Message);
                return false;
            }
        }
    }
}