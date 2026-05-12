using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class DoiMatKhau : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public DoiMatKhau(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void DoiMatKhau_Load(object sender, EventArgs e)
        {
            txtMKCu.UseSystemPasswordChar = true;
            txtMKMoi.UseSystemPasswordChar = true;
        }

        private void btnDoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMKCu.Text) || string.IsNullOrWhiteSpace(txtMKMoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraMatKhauHopLe(txtMKMoi.Text))
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 1 chữ cái, 1 chữ số và 1 ký tự đặc biệt!",
                    "Mật khẩu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đổi mật khẩu không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.No)
            {
                return; 
            }
            try
            {
                string sqlCheck = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDn = @TenDN AND MatKhau = @MatKhau";
                SqlParameter[] checkParams =
                {
                    new SqlParameter("@TenDN", nguoiDangNhap),
                    new SqlParameter("@MatKhau", txtMKCu.Text)
                };

                object result = kn.ThucThiTraVeGiaTri(sqlCheck, checkParams);
                int count = (result != null) ? Convert.ToInt32(result) : 0;

                if (count == 0)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] nhập sai mật khẩu cũ.");

                    return;
                }

                string sqlUpdate = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDn = @TenDN";
                SqlParameter[] updateParams =
                {
                    new SqlParameter("@MatKhauMoi", txtMKMoi.Text),
                    new SqlParameter("@TenDN", nguoiDangNhap)
                };

                int rowsAffected = kn.ThucThiKhongTraVe(sqlUpdate, updateParams);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Tài khoản '{nguoiDangNhap}' đã đổi mật khẩu thành công.");
                    txtMKCu.Clear();
                    txtMKMoi.Clear();
                }
                else
                {
                    MessageBox.Show("Không thể đổi mật khẩu. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KiemTraMatKhauHopLe(string matKhau)
        {
            string pattern = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{6,}$";
            return Regex.IsMatch(matKhau, pattern);
        }
    }
}
