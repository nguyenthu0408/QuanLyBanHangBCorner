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
    public partial class QuanTriVien : Form
    {
        private string tenDangNhap; 
        public QuanTriVien(string tenDN)
        {
            InitializeComponent();
            tenDangNhap = tenDN;
        }

        private void btnQLKM_Click(object sender, EventArgs e)
        {

        }

        private void btnDX_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn đăng xuất không?",
                    "Xác nhận đăng xuất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LogHelper.WriteLog($"[{tenDangNhap}] đã đăng xuất khỏi hệ thống.");

                    MessageBox.Show("Đăng xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    DangNhap f = new DangNhap();
                    f.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void QuanTriVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LogHelper.WriteLog("Người dùng đã thoát chương trình.");
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
        private int DemYeuCauChuaXuLy()
        {
            string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
            int count = 0;

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length >= 4 && parts[3].Trim() == "Chưa xử lý")
                    {
                        count++;
                    }
                }
            }

            return count;
        }
        private void HienThiFormCon(Form formCon)
        {
            panel1.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            panel1.Controls.Add(formCon);
            formCon.Show();
        }
        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            DoiMatKhau frm = new DoiMatKhau(tenDangNhap);
            HienThiFormCon(frm);
        }
        public void CapNhatSoLuongYeuCauTuBenNgoai(int soLuongMoi)
        {
            btnQLTK.Text = $"Quản lý tài khoản ({soLuongMoi})";
        }
        public void CapNhatSoLuongYeuCau()
        {
            int soLuongChuaXuLy = DemYeuCauChuaXuLy();
            btnQLTK.Text = $"Quản lý tài khoản ({soLuongChuaXuLy})";
        }

        private void QuanTriVien_Load(object sender, EventArgs e)
        {
            int soLuongChuaXuLy = DemYeuCauChuaXuLy();
            btnQLTK.Text = $"Quản lý tài khoản ({soLuongChuaXuLy})";
            CapNhatSoLuong();
        }
        public void CapNhatSoLuong()
        {
            string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
            int soYeuCauCapLaiMK = 0;
            int soYeuCauKhac = 0;

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('|');
                    if (parts.Length < 4)
                        continue;

                    string tinhTrang = parts[3].Trim();
                    if (!tinhTrang.Equals("Chưa xử lý", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string p3 = parts[2].Trim();
                    if (System.Text.RegularExpressions.Regex.IsMatch(p3, @"^\d{9,11}$"))
                    {
                        soYeuCauCapLaiMK++;
                    }
                    else
                    {
                        soYeuCauKhac++;
                    }
                }
            }
            xemYêuCầuCấpLạiMậtKhẩuToolStripMenuItem.Text = $"Xem danh sách yêu cầu cấp lại mật khẩu ({soYeuCauCapLaiMK})";
            xemDanhSáchYêuCầuHỗTrợToolStripMenuItem.Text = $"Xem danh sách yêu cầu hỗ trợ ({soYeuCauKhac})";
        }


        private void QuanTriVien_Activated(object sender, EventArgs e)
        {
            CapNhatSoLuongYeuCau();
        }

        private void btnQLNV_Click(object sender, EventArgs e)
        {
            
        }

        private void btnQLTK_Click(object sender, EventArgs e)
        {
            
        }

        private void btnQTHT_Click(object sender, EventArgs e)
        {
            QuanTriHT frm = new QuanTriHT(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnThemNV_Click(object sender, EventArgs e)
        {
            QuanLyNV frm = new QuanLyNV(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnTimNV_Click(object sender, EventArgs e)
        {
            QuanLyNV frm = new QuanLyNV(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnThemTK_Click(object sender, EventArgs e)
        {
            QuanLyTK frm = new QuanLyTK(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnTimTK_Click(object sender, EventArgs e)
        {
            QuanLyTK frm = new QuanLyTK(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void xemYêuCầuCấpLạiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyTK frm = new QuanLyTK(tenDangNhap);
            HienThiFormCon(frm);
            frm.LoadDanhSachYeuCauCapLaiMK();
        }

        private void xemDanhSáchYêuCầuHỗTrợToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyTK frm = new QuanLyTK(tenDangNhap);
            HienThiFormCon(frm);
            frm.LoadDanhSachYeuCauHoTro();
        }

        private void btnTroGiup_Click(object sender, EventArgs e)
        {
            TroGiup frm = new TroGiup();
            HienThiFormCon(frm);
        }
    }
}
