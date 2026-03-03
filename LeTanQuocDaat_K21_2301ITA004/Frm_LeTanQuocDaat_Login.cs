using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LeTanQuocDaat_K21_2301ITA004
{
    public partial class Frm_LeTanQuocDaat_Login : Form
    {
        public Frm_LeTanQuocDaat_Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nh?p Username và Password", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cls_lqtd_User.AuthenticateUser(username, password))
            {
                MessageBox.Show("??ng nh?p thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Frm_LeTanQuocDaat_TimKiem searchForm = new Frm_LeTanQuocDaat_TimKiem();
                searchForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username ho?c Password không chính xác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Frm_LeTanQuocDaat_Login_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}
