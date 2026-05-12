using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class QuenMatKhau : Form
    {
        public QuenMatKhau()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            DangNhap f = new DangNhap(); 
            f.Show();
        }

        private void btnGui_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDN.Text.Trim();
                string maNV = txtMaNV.Text.Trim();
                string sdt = txtSDT.Text.Trim();

                if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(sdt))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");

                string line = $"{tenDN} quên mật khẩu|{maNV}|{sdt}|Chưa xử lý";

                File.AppendAllText(filePath, line + Environment.NewLine, Encoding.UTF8);

                LogHelper.WriteLog($"Người dùng '{tenDN}' đã gửi yêu cầu cấp lại mật khẩu (Mã NV: {maNV}, SDT: {sdt}) vào lúc {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                MessageBox.Show("Gửi yêu cầu thành công! Quản trị viên sẽ liên hệ qua SĐT bạn đã cung cấp để cấp lại mật khẩu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTenDN.Clear();
                txtMaNV.Clear();
                txtSDT.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi yêu cầu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LogHelper.WriteLog($"Lỗi khi người dùng '{txtTenDN.Text}' gửi yêu cầu đổi mật khẩu: {ex.Message}");
            }
        }

        private void QuenMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
