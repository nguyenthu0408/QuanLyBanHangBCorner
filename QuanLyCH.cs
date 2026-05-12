using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class QuanLyCH : Form
    {
        private string tenDangNhap;
        public QuanLyCH(string tenDN)
        {
            InitializeComponent();
            tenDangNhap = tenDN;
        }

        private void btnQLKM_Click(object sender, EventArgs e)
        {
            DoiMatKhau frm = new DoiMatKhau(tenDangNhap);
            HienThiFormCon(frm);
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

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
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

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            
        }

        private void QuanLyCH_FormClosing(object sender, FormClosingEventArgs e)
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

        private void btnHT_Click(object sender, EventArgs e)
        {
            HoTro frm = new HoTro(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnQuanLyBH_Click(object sender, EventArgs e)
        {
            
        }

        private void btnThemNCC_Click(object sender, EventArgs e)
        {
            QuanLyNCC frm = new QuanLyNCC(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnTimKiemNCC_Click(object sender, EventArgs e)
        {
            QuanLyNCC frm = new QuanLyNCC(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnThemDM_Click(object sender, EventArgs e)
        {
            QuanLyDanhMuc frm = new QuanLyDanhMuc(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnTraCuuDM_Click(object sender, EventArgs e)
        {
            QuanLyDanhMuc frm = new QuanLyDanhMuc(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void thêmSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLySP frm = new QuanLySP(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnTimKiemSP_Click(object sender, EventArgs e)
        {
            QuanLySP frm = new QuanLySP(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnThemKM_Click(object sender, EventArgs e)
        {
            QuanLyKM frm = new QuanLyKM(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void traCứuKhuyếnMãiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyKM frm = new QuanLyKM(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void traCứuHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TraCuuHoaDon frm = new TraCuuHoaDon(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThongKe frm = new ThongKe(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void doanhThuTheoNgàyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BCDTTheoNgay frm = new BCDTTheoNgay(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void doanhThuTheoThángToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BCDTTheoThang frm = new BCDTTheoThang(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void doanhThuTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BCDTTheoNam frm = new BCDTTheoNam(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void tìmKiếmCaLàmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TraCuuCa frm = new TraCuuCa(tenDangNhap);
            HienThiFormCon(frm);
        }

        private void btnTroGiup_Click(object sender, EventArgs e)
        {
            TroGiup frm = new TroGiup();
            HienThiFormCon(frm);
        }
    }
}
