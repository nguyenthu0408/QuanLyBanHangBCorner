using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    internal class KetNoi
    {
        private readonly string chuoiKetNoi = "Data Source=DESKTOP-BIU2MUR\\SQLEXPRESS;Initial Catalog=09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner;Integrated Security=True;";
        private readonly string chuoiKetNoiMaster = "Data Source=DESKTOP-BIU2MUR\\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;";

        public SqlConnection LayKetNoi()
        {
            return new SqlConnection(chuoiKetNoi);
        }
        public SqlConnection KetNoiMaster()
        {
            return new SqlConnection(chuoiKetNoiMaster);
        }
        public SqlDataReader DocDuLieu(string cauLenh, SqlParameter[] thamSo)
        {
            SqlConnection ketNoi = LayKetNoi();
            SqlCommand lenh = new SqlCommand(cauLenh, ketNoi);

            if (thamSo != null)
            {
                lenh.Parameters.AddRange(thamSo);
            }

            ketNoi.Open();
            return lenh.ExecuteReader(CommandBehavior.CloseConnection);
        }
        public DataTable LayBang(string cauLenh, SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = LayKetNoi())
            {
                using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                {
                    if (thamSo != null)
                    {
                        lenh.Parameters.AddRange(thamSo);
                    }

                    using (SqlDataAdapter boThichUng = new SqlDataAdapter(lenh))
                    {
                        DataTable bang = new DataTable();
                        boThichUng.Fill(bang);
                        return bang;
                    }
                }
            }
        }
        public int ThucThiKhongTraVe(string cauLenh, SqlParameter[] thamSo)
        {
            int soDongAnhHuong = 0;

            try
            {
                using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
                {
                    ketNoi.Open();
                    using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                    {
                        if (thamSo != null && thamSo.Length > 0)
                        {
                            lenh.Parameters.AddRange(thamSo);
                        }

                        soDongAnhHuong = lenh.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

            return soDongAnhHuong;
        }
        public object LayGiaTriDon(string cauLenh, SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = LayKetNoi())
            {
                using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                {
                    if (thamSo != null)
                    {
                        lenh.Parameters.AddRange(thamSo);
                    }

                    ketNoi.Open();
                    return lenh.ExecuteScalar();
                }
            }
        }
        public DataTable LayDuLieu(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public object ThucThiCoTraVe(string cauLenh)
        {
            object ketQua = null;

            try
            {
                using (SqlConnection ketNoi = LayKetNoi())
                {
                    using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                    {
                        ketNoi.Open();
                        ketQua = lenh.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn: " + ex.Message);
            }

            return ketQua;
        }
        public object ThucThiCoTraVe(string cauLenh, SqlParameter[] thamSo)
        {
            object ketQua = null;

            try
            {
                using (SqlConnection ketNoi = LayKetNoi())
                {
                    using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
                    {
                        if (thamSo != null)
                        {
                            lenh.Parameters.AddRange(thamSo);
                        }

                        ketNoi.Open();
                        ketQua = lenh.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn: " + ex.Message);
            }

            return ketQua;
        }
        public DataTable laydlbang(string tensp, SqlParameter[] thamSo = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
            {
                using (SqlCommand cmd = new SqlCommand(tensp, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (thamSo != null)
                        cmd.Parameters.AddRange(thamSo);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
        private DataTable GetData(string sql)
        {
            using (SqlConnection conn = LayKetNoi())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public object laygiatridon(string tensp, SqlParameter[] thamso)
        {
            using (SqlConnection ketNoi = LayKetNoi())
            {
                using (SqlCommand cmd = new SqlCommand(tensp, ketNoi))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (thamso != null)
                        cmd.Parameters.AddRange(thamso);
                    ketNoi.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
        public SqlDataReader laydulieureader(string tensp, SqlParameter[] thamSo, out SqlConnection conn)
        {
            conn = LayKetNoi();
            conn.Open();
            SqlCommand cmd = new SqlCommand(tensp, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (thamSo != null)
                cmd.Parameters.AddRange(thamSo);
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
        public object thucthitrave(string tensp, SqlParameter[] thamSo, string output)
        {
            using (SqlConnection conn = LayKetNoi())
            {
                using (SqlCommand cmd = new SqlCommand(tensp, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (thamSo != null)
                        cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return cmd.Parameters[output]?.Value;
                }
            }
        }

        public object thucthicotrave(string tensp, SqlParameter[] thamSo = null)
        {
            using (SqlConnection conn = LayKetNoi())
            {
                using (SqlCommand cmd = new SqlCommand(tensp, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (thamSo != null)
                        cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
        public void thucthikhongtrave(string tensp, SqlParameter[] thamSo = null)
        {
            using (SqlConnection conn = LayKetNoi())
            {
                using (SqlCommand cmd = new SqlCommand(tensp, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (thamSo != null)
                        cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void thucthikhongtravemaster(string tensp, SqlParameter[] thamSo = null)
        {
            using (SqlConnection conn = KetNoiMaster())
            {
                using (SqlCommand cmd = new SqlCommand(tensp, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (thamSo != null)
                        cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DongKetNoi(SqlConnection ketNoi)
        {
            if (ketNoi != null && ketNoi.State != ConnectionState.Closed)
            {
                ketNoi.Close();
            }
        }
        public object ThucThiTraVeGiaTri(string sql, SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }
        public int ThucThi(string sql, Dictionary<string, object> parameters = null)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection conn = LayKetNoi())
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null)
                        {
                            foreach (var p in parameters)
                            {
                                cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                            }
                        }

                        conn.Open();
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return rowsAffected;
        }
        public int ThucThi(string sql, SqlParameter[] parameters)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection conn = LayKetNoi())
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null && parameters.Length > 0)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi SQL: " + ex.Message);
            }
            return rowsAffected;
        }

        public string KiemTraDangNhap(string tenDN, string matKhau)
        {
            string quyen = null;
            string cauLenh = "SELECT Quyen_Tk FROM TaiKhoan WHERE TenDN = @TenDN AND MatKhau = @MatKhau";

            using (SqlConnection conn = LayKetNoi())
            {
                using (SqlCommand cmd = new SqlCommand(cauLenh, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDN", tenDN);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                    conn.Open();
                    object ketQua = cmd.ExecuteScalar();

                    if (ketQua != null)
                    {
                        quyen = ketQua.ToString();
                    }
                }
            }

            return quyen;
        }
    }
}
