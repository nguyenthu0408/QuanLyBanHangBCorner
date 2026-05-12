using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class BCDTTheoThang : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public BCDTTheoThang(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            string sql = "SELECT Ma_Nv FROM TaiKhoan WHERE TenDn = @TenDn";
            DataTable dtNv = kn.LayBang(sql, new SqlParameter[]
{
    new SqlParameter("@TenDn", nguoiDangNhap)
});

            if (dtNv.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhân viên!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maNv = dtNv.Rows[0]["Ma_Nv"].ToString();
            string sqlTen = "SELECT Ho_Nv, Ten_Nv FROM NhanVien WHERE Ma_Nv = @MaNv";
            DataTable dtHoTen = kn.LayBang(sqlTen, new SqlParameter[]
            {
        new SqlParameter("@MaNv", maNv)
            });

            string nguoiLap = "";
            if (dtHoTen.Rows.Count > 0)
            {
                nguoiLap = dtHoTen.Rows[0]["Ho_Nv"].ToString() + " " + dtHoTen.Rows[0]["Ten_Nv"].ToString();
            }
            if (string.IsNullOrWhiteSpace(txtThang.Text) || string.IsNullOrWhiteSpace(txtNam.Text))
            {
                MessageBox.Show("Vui lòng nhập tháng và năm cần tạo báo cáo!", "Thông báo");
                return;
            }

            if (!int.TryParse(txtThang.Text, out int thang) || !int.TryParse(txtNam.Text, out int nam))
            {
                MessageBox.Show("Tháng hoặc năm không hợp lệ!", "Lỗi");
                return;
            }

            if (thang < 1 || thang > 12)
            {
                MessageBox.Show("Tháng phải từ 1 đến 12!", "Lỗi");
                return;
            }

            if (nam < 2000 || nam > 2100)
            {
                MessageBox.Show("Năm phải trong khoảng 2000 - 2100!", "Lỗi");
                return;
            }

            BCDoanhThuTheoThang rpt = new BCDoanhThuTheoThang();
            rpt.SetParameterValue("ThangBaoCao", thang);
            rpt.SetParameterValue("NamBaoCao", nam);
            rpt.SetParameterValue("Nguoi", maNv);
            rpt.SetParameterValue("NguoiLap", nguoiLap);
            rpt.SetParameterValue("ThangNam", $"Tháng {thang}/{nam}");

            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Visible = true;
            LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã tạo báo cáo doanh thu THÁNG: {thang:00}/{nam}");
            return;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (crystalReportViewer1.ReportSource == null)
                {
                    MessageBox.Show("Chưa có báo cáo để in!");
                    return;
                }

                ReportDocument rpt = (ReportDocument)crystalReportViewer1.ReportSource;

                string folder = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\BaoCao";
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = "";
                string fullPath = "";
                int thang = 0, nam = 0;

                try
                {
                    var val = rpt.ParameterFields["ThangNam"].CurrentValues[0] as ParameterDiscreteValue;
                    string txt = val.Value.ToString();

                    string[] parts = txt.Replace("Tháng", "").Trim().Split('/');
                    thang = int.Parse(parts[0]);
                    nam = int.Parse(parts[1]);
                }
                catch { }

                fileName = $"Báo cáo doanh thu tháng {thang:00}-{nam}.pdf";
                fullPath = Path.Combine(folder, fileName);

                int i = 1;
                while (File.Exists(fullPath))
                {
                    fileName = $"Báo cáo doanh thu tháng {thang:00}-{nam} ({i}).pdf";
                    fullPath = Path.Combine(folder, fileName);
                    i++;
                }
                rpt.ExportToDisk(ExportFormatType.PortableDocFormat, fullPath);

                MessageBox.Show($"Đã xuất báo cáo!\n{fullPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in báo cáo: " + ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtThang.Clear();
            txtNam.Clear();
            crystalReportViewer1.ReportSource = null;
            crystalReportViewer1.Visible = false;
        }
    }
}
