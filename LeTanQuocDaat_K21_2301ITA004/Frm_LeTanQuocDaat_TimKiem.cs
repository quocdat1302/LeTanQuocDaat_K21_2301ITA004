using System;
using System.Data;
using System.Windows.Forms;

namespace LeTanQuocDaat_K21_2301ITA004
{
    public partial class Frm_LeTanQuocDaat_TimKiem : Form
    {
        private cls_lqtd_HoaDon hoaDon;

        public Frm_LeTanQuocDaat_TimKiem()
        {
            InitializeComponent();
            hoaDon = new cls_lqtd_HoaDon();
        }

        private void Frm_LeTanQuocDaat_TimKiem_Load(object sender, EventArgs e)
        {
            rbtnProductName.Checked = true;
            dtFromDate.Value = DateTime.Now;
            dtToDate.Value = DateTime.Now;
            numYear.Value = DateTime.Now.Year;
        }

        private void rbtnProductName_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnProductName.Checked)
            {
                pnlProductSearch.Visible = true;
                pnlDateSearch.Visible = false;
                pnlCustomerSearch.Visible = false;
                pnlMonthSearch.Visible = false;
            }
        }

        private void rbtnByDate_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnByDate.Checked)
            {
                pnlProductSearch.Visible = false;
                pnlDateSearch.Visible = true;
                pnlCustomerSearch.Visible = false;
                pnlMonthSearch.Visible = false;
            }
        }

        private void rbtnByCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnByCustomer.Checked)
            {
                pnlProductSearch.Visible = false;
                pnlDateSearch.Visible = false;
                pnlCustomerSearch.Visible = true;
                pnlMonthSearch.Visible = false;
            }
        }

        private void rbtnByMonth_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnByMonth.Checked)
            {
                pnlProductSearch.Visible = false;
                pnlDateSearch.Visible = false;
                pnlCustomerSearch.Visible = false;
                pnlMonthSearch.Visible = true;
            }
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            if (string.IsNullOrEmpty(productName))
            {
                MessageBox.Show("Vui lòng nh?p tên s?n ph?m", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = hoaDon.SearchByProductName(productName);
            dgvResults.DataSource = dt;
        }

        private void btnSearchDate_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtFromDate.Value;
            DateTime toDate = dtToDate.Value;

            if (fromDate > toDate)
            {
                MessageBox.Show("Ngày t? ph?i nh? h?n ho?c b?ng ngày ??n", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = hoaDon.SearchByDate(fromDate, toDate);
            dgvResults.DataSource = dt;
        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();
            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Vui lòng nh?p tên khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = hoaDon.SearchByCustomerName(customerName);
            dgvResults.DataSource = dt;
        }

        private void btnSearchMonth_Click(object sender, EventArgs e)
        {
            int month = (int)numMonth.Value;
            int year = (int)numYear.Value;

            if (month < 1 || month > 12)
            {
                MessageBox.Show("Tháng ph?i t? 1 ??n 12", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = hoaDon.GetMonthlyStatistics(month, year);
            dgvResults.DataSource = dt;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
