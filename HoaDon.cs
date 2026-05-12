using CrystalDecisions.CrystalReports.Engine;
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
    public partial class HoaDon : Form
    {
        KetNoi kn = new KetNoi();
        private DataTable dtReport;
        private string maHd, khachHang, maCa, nguoiLap;
        private decimal chietKhau, tongTien;
        private decimal tienKhachDua;
        private decimal tienThoi;

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (crystalReportViewer1.ReportSource != null)
                {
                    string pdfPath = $@"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\HoaDon\HD.pdf";

                    // Nếu file đã tồn tại, xóa đi trước
                    if (System.IO.File.Exists(pdfPath))
                    {
                        System.IO.File.Delete(pdfPath);
                    }

                    ReportDocument rpt = (ReportDocument)crystalReportViewer1.ReportSource;
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, pdfPath);
                    MessageBox.Show($"Đã xuất báo cáo hóa đơn!\n{pdfPath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in báo cáo: " + ex.Message);
            }
        }

        private string nguoiDangNhap;
        public HoaDon(string tenDN, DataTable dt, string maHD, string KH, string maCa, string nguoiLap, decimal ck, decimal tongTien, decimal tienKhachDua,
    decimal tienThoi)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
            dtReport = dt;
            maHd = maHD;
            khachHang = KH;
            this.maCa = maCa;
            this.nguoiLap = nguoiLap;
            chietKhau = ck;
            this.tongTien = tongTien; 
            this.tienKhachDua = tienKhachDua;
            this.tienThoi = tienThoi;
        }

        private void HoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                string reportPath = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\HD.rpt";
                ReportDocument rpt = new ReportDocument();
                rpt.Load(reportPath);

                rpt.SetDataSource(dtReport);

                rpt.SetParameterValue("MaHD", maHd);
                rpt.SetParameterValue("MaHoaDon", maHd);
                rpt.SetParameterValue("KH", khachHang);
                rpt.SetParameterValue("Ca", maCa);
                rpt.SetParameterValue("NguoiLap", nguoiLap);
                rpt.SetParameterValue("CK", (chietKhau * 100).ToString("0.#") + "%");
                rpt.SetParameterValue("TongTien", tongTien);
                rpt.SetParameterValue("Dua", 0);
                rpt.SetParameterValue("Thoi", 0);
                rpt.SetParameterValue("Ngay", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message);
            }
        }
    }
}
