using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace LeTanQuocDaat_K21_2301ITA004
{
    public class cls_lqtd_HoaDon
    {
        public DataTable SearchByProductName(string productName)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = cls_lqtd_DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            h.MaHD as 'Mã H?',
                            h.NgayLap as 'Ngày l?p',
                            kh.TenKH as 'Khách hàng',
                            hang.TenHang as 'Tên s?n ph?m',
                            cthd.SoLuong as 'S? l??ng',
                            (cthd.SoLuong * hang.DonGia) as 'Thành ti?n'
                        FROM letanquocdat_tbl_HoaDon h
                        JOIN letanquocdat_tbl_KhachHang kh ON h.MaKH = kh.MaKH
                        JOIN letanquocdat_tbl_CTHD cthd ON h.MaHD = cthd.MaHD
                        JOIN letanquocdat_tbl_Hang hang ON cthd.MaHang = hang.MaHang
                        WHERE hang.TenHang LIKE @productName
                        ORDER BY h.NgayLap DESC";
                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@productName", "%" + productName + "%");
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBoxEx.Show("L?i: " + ex.Message);
            }
            return dt;
        }

        public DataTable SearchByDate(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = cls_lqtd_DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            h.MaHD as 'Mã H?',
                            h.NgayLap as 'Ngày l?p',
                            kh.TenKH as 'Khách hàng',
                            hang.TenHang as 'Tên s?n ph?m',
                            cthd.SoLuong as 'S? l??ng',
                            hang.DonGia as '??n giá',
                            (cthd.SoLuong * hang.DonGia) as 'Thành ti?n'
                        FROM letanquocdat_tbl_HoaDon h
                        JOIN letanquocdat_tbl_KhachHang kh ON h.MaKH = kh.MaKH
                        JOIN letanquocdat_tbl_CTHD cthd ON h.MaHD = cthd.MaHD
                        JOIN letanquocdat_tbl_Hang hang ON cthd.MaHang = hang.MaHang
                        WHERE DATE(h.NgayLap) BETWEEN @fromDate AND @toDate
                        ORDER BY h.NgayLap DESC";
                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                        cmd.Parameters.AddWithValue("@toDate", toDate.Date);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBoxEx.Show("L?i: " + ex.Message);
            }
            return dt;
        }

        public DataTable SearchByCustomerName(string customerName)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = cls_lqtd_DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            kh.MaKH as 'Mã KH',
                            kh.TenKH as 'Tên khách hàng',
                            kh.DiaChi as '??a ch?',
                            kh.SoDienThoai as 'S? ?i?n tho?i',
                            COUNT(h.MaHD) as 'S? l?n mua'
                        FROM letanquocdat_tbl_KhachHang kh
                        LEFT JOIN letanquocdat_tbl_HoaDon h ON kh.MaKH = h.MaKH
                        WHERE kh.TenKH LIKE @customerName
                        GROUP BY kh.MaKH, kh.TenKH, kh.DiaChi, kh.SoDienThoai
                        ORDER BY COUNT(h.MaHD) DESC";
                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@customerName", "%" + customerName + "%");
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBoxEx.Show("L?i: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetMonthlyStatistics(int month, int year)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = cls_lqtd_DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            h.MaHD as 'Mã H?',
                            h.NgayLap as 'Ngày l?p',
                            kh.TenKH as 'Khách hàng',
                            SUM(cthd.SoLuong * hang.DonGia) as 'T?ng ti?n'
                        FROM letanquocdat_tbl_HoaDon h
                        JOIN letanquocdat_tbl_KhachHang kh ON h.MaKH = kh.MaKH
                        JOIN letanquocdat_tbl_CTHD cthd ON h.MaHD = cthd.MaHD
                        JOIN letanquocdat_tbl_Hang hang ON cthd.MaHang = hang.MaHang
                        WHERE MONTH(h.NgayLap) = @month AND YEAR(h.NgayLap) = @year
                        GROUP BY h.MaHD, h.NgayLap, kh.TenKH
                        ORDER BY h.NgayLap DESC";
                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBoxEx.Show("L?i: " + ex.Message);
            }
            return dt;
        }
    }

    public static class MessageBoxEx
    {
        public static void Show(string message)
        {
            System.Windows.Forms.MessageBox.Show(message);
        }
    }
}
