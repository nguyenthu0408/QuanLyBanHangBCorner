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
    public partial class HoTro : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public HoTro(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void HoTro_Load(object sender, EventArgs e)
        {
            txtVanDe.Multiline = true;
            txtVanDe.ScrollBars = ScrollBars.Vertical;
            LogHelper.EnsureLogFileExists();
        }

        private void btnDoi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVanDe.Text))
            {
                MessageBox.Show("Vui lòng nhập nội dung vấn đề cần hỗ trợ!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
                string thoiGian = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string duLieu = $"{nguoiDangNhap}|{txtVanDe.Text.Replace("\r\n", " ")}|{thoiGian}|Chưa xử lý";

                File.AppendAllText(filePath, duLieu + Environment.NewLine, Encoding.UTF8);

                LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã gửi yêu cầu hỗ trợ: \"{txtVanDe.Text}\" vào lúc {thoiGian}");

                MessageBox.Show("Gửi yêu cầu hỗ trợ thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtVanDe.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi yêu cầu: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

                LogHelper.WriteLog($"Lỗi khi '{nguoiDangNhap}' gửi yêu cầu hỗ trợ: {ex.Message}");
            }
        }
    }
}
