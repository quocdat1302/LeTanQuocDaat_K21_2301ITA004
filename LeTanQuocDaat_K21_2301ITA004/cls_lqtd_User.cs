using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace LeTanQuocDaat_K21_2301ITA004
{
    public class cls_lqtd_User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public static bool AuthenticateUser(string username, string password)
        {
            try
            {
                using (MySqlConnection conn = cls_lqtd_DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM letanquocdat_tbl_User WHERE Username = @username AND Password = @password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("L?i k?t n?i: " + ex.Message);
                return false;
            }
        }
    }
}
