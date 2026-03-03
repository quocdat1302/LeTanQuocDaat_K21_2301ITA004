using System;
using MySql.Data.MySqlClient;

namespace LeTanQuocDaat_K21_2301ITA004
{
    public class cls_lqtd_DatabaseConnection
    {
        // Connection string for MySQL
        private static readonly string connectionString = "Server=localhost;Database=letanquocdat_test;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("L?i k?t n?i c? s? d? li?u: " + ex.Message);
                return false;
            }
        }
    }
}
