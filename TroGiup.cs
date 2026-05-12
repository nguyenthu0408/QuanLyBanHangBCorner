using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class TroGiup : Form
    {
        public TroGiup()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\DangNhap.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\DangXuat.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\QuenMatKhau.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\DoiMatKhau.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\BaoLoi.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemNhanVien.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TimKiemNhanVien.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinNhanVien.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XoaNhanVien.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XemYeuCauCapLaiMatKhau.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XemYeuCauHoTro.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemTaiKhoan.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TraCuuTaiKhoan.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinTaiKhoan.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XoaTaiKhoan.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SaoLuuDuLieu.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem16_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\PhucHoiDuLieu.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem17_Click_1(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThietLapLich.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem18_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XemNhatKy.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem19_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemNhaCungCap.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TimKiemNhaCungCap.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinNhaCungCap.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem22_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XoaNhaCungCap.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem23_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemDanhMuc.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem24_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinDanhMuc.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem25_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TimKiemDanhMuc.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem26_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XoaDanhMuc.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem27_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemSanPham.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem28_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinSanPham.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem29_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TimKiemSanPham.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem30_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XoaSanPham.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem32_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemChuongTrinh.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem33_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TraCuuKhuyenMai.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem34_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinChuongTrinh.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem35_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TraCuuHoaDon.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem36_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XoaKhuyenMai.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem37_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThongKe.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem38_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TaoBCDTTheoNgay.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem39_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TaoBCDTTheoThang.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem40_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TaoBCDTTheoNam.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem41_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\XemThongTinCa.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem42_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\MoCa.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem43_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThanhToan.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem44_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\KetCa.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem45_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\ThemKhachHang.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem46_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TimKiemKhachHang.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem47_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\SuaThongTinKhachHang.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void trợGiúpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TroGiup.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem31_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\TroGiup.htm";

                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show("File không tồn tại: " + filePath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
