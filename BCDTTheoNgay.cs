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
    public partial class BCDTTheoNgay : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public BCDTTheoNgay(string tenDN)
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
            string nguoi = maNv; 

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

            if (txtNgay.Text == "" || txtThang.Text == "" || txtNam.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ ngày, tháng và năm cần tạo báo cáo!", "Thông báo");
                return;
            }

            string ngayStr = $"{txtNgay.Text.PadLeft(2, '0')}/{txtThang.Text.PadLeft(2, '0')}/{txtNam.Text}";
            if (!DateTime.TryParseExact(ngayStr, "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime ngayBaoCao))
            {
                MessageBox.Show("Ngày không hợp lệ!", "Lỗi");
                return;
            }

            BCDoanhThuTheoNgay rpt = new BCDoanhThuTheoNgay();
            rpt.SetParameterValue("NgayBaoCao", ngayBaoCao);
            rpt.SetParameterValue("Nguoi", nguoi);       
            rpt.SetParameterValue("NguoiLap", nguoiLap);
            rpt.SetParameterValue("Ngay", ngayBaoCao);

            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Visible = true;

            LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã tạo báo cáo doanh thu NGÀY: {ngayBaoCao:dd/MM/yyyy}");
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
                    DateTime ngay = DateTime.Now;

                    try
                    {
                        var val = rpt.ParameterFields["Ngay"].CurrentValues[0] as ParameterDiscreteValue;
                        ngay = Convert.ToDateTime(val.Value);
                    }
                    catch { }

                    fileName = $"Báo cáo doanh thu theo ngày {ngay:dd-MM-yyyy}.pdf";
                    fullPath = Path.Combine(folder, fileName);

                    int i = 1;
                    while (File.Exists(fullPath))
                    {
                        fileName = $"Báo cáo doanh thu theo ngày {ngay:dd-MM-yyyy} ({i}).pdf";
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
            txtNgay.Clear();
            txtThang.Clear();
            txtNam.Clear();
            crystalReportViewer1.ReportSource = null;
            crystalReportViewer1.Visible = false;
        }
    }
}
