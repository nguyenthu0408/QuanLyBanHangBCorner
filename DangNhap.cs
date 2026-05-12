using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnDangNhap;
            LogHelper.EnsureLogFileExists();
            txtMK.Text = "Mật khẩu";
            txtMK.ForeColor = Color.Gray;
            txtMK.UseSystemPasswordChar = false;
        }

        private void DangNhap_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null; 
        }

        private void txtTenDN_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtTenDN_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDN.Text))
            {
                txtTenDN.Text = "Tên đăng nhập";
                txtTenDN.ForeColor = Color.Gray;
            }
        }

        private void txtTenDN_Click(object sender, EventArgs e)
        {
            if (txtTenDN.Text == "Tên đăng nhập")
            {
                txtTenDN.Text = "";
                txtTenDN.ForeColor = Color.Black;
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDN.Text.Trim();
            string matKhau = txtMK.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenDN) || tenDN == "Tên đăng nhập")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(matKhau) || matKhau == "Mật khẩu")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMK.Focus();
                return;
            }

            string quyen = KiemTraDangNhap(tenDN, matKhau);

            if (quyen == null)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog($"Đăng nhập thất bại - Sai thông tin tài khoản: {tenDN}");
                return;
            }

            if (quyen == "NGHI_LAM")
            {
                MessageBox.Show("Nhân viên này đã nghỉ làm, không được truy cập hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LogHelper.WriteLog($"Đăng nhập thất bại - Nhân viên đã nghỉ làm: {tenDN}");
                return;
            }

            MessageBox.Show($"Đăng nhập thành công với quyền: {quyen}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogHelper.WriteLog($"Đăng nhập thành công - Tài khoản: {tenDN}, Quyền: {quyen}");

            this.Hide();

            switch (quyen)
            {
                case "Quản lý cửa hàng":
                    new QuanLyCH(tenDN).ShowDialog();
                    break;
                case "Nhân viên thu ngân":
                    new ThuNgan(tenDN).ShowDialog();
                    break;
                case "Quản trị viên":
                    new QuanTriVien(tenDN).ShowDialog();
                    break;
                default:
                    MessageBox.Show("Quyền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

            // Reset form sau khi đóng form con
            txtMK.Text = "Mật khẩu";
            txtMK.ForeColor = Color.Gray;
            txtMK.UseSystemPasswordChar = false;

            txtTenDN.Text = "Tên đăng nhập";
            txtTenDN.ForeColor = Color.Gray;

            this.Show();
            this.ActiveControl = null;
        }

        private void txtMK_Click(object sender, EventArgs e)
        {
            if (txtMK.Text == "Mật khẩu")
            {
                txtMK.Text = "";
                txtMK.ForeColor = Color.Black;
                txtMK.UseSystemPasswordChar = true; 
            }
        }

        private void txtMK_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMK.Text))
            {
                txtMK.UseSystemPasswordChar = false; 
                txtMK.Text = "Mật khẩu";
                txtMK.ForeColor = Color.Gray;
            }
        }

        private void txtMK_Enter(object sender, EventArgs e)
        {
            if (txtMK.Text == "Mật khẩu")
            {
                txtMK.Text = "";
                txtMK.ForeColor = Color.Black;
                txtMK.UseSystemPasswordChar = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }

        private void txtTenDN_Enter(object sender, EventArgs e)
        {

        }

        private void DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            LogHelper.WriteLog("Chương trình đã được đóng bởi người dùng (biểu tượng X hoặc thoát hệ thống).");
            Application.Exit(); 
        }
        public string KiemTraDangNhap(string tenDN, string matKhau)
        {
            string quyen = null;

            string sql = @"
SELECT tk.Quyen_Tk, nv.TinhTrang
FROM TaiKhoan tk
INNER JOIN NhanVien nv ON tk.Ma_Nv = nv.Ma_Nv
WHERE tk.TenDn = @TenDN AND tk.MatKhau = @MatKhau";

            KetNoi kn = new KetNoi();
            using (SqlConnection conn = kn.LayKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenDN", tenDN);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int tinhTrang = Convert.ToInt32(reader["TinhTrang"]);
                        if (tinhTrang == 0) // 0 = đã nghỉ làm
                            return "NGHI_LAM";

                        quyen = reader["Quyen_Tk"].ToString();
                    }
                }
            }

            return quyen;
        }
        private void btnQuenMatKhau_Click(object sender, EventArgs e)
        {
            LogHelper.WriteLog($"Người dùng '{txtTenDN.Text}' đã chọn chức năng Quên mật khẩu.");
            QuenMatKhau frmQuenMK = new QuenMatKhau();
            this.Hide(); 
            frmQuenMK.ShowDialog(); 

            this.Show();
            this.ActiveControl = null;
        }
    }
}
