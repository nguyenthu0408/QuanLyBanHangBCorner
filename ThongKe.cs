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
    public partial class ThongKe : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public ThongKe(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            chartThongKe.Series.Clear();
            LoadCboLoaiThongKe();
            LoadCboTrongKhoang();
        }
        private void LoadCboLoaiThongKe()
        {
            cboLoaiThongKe.Items.Clear();
            cboLoaiThongKe.Items.Add("Top 10 mặt hàng bán chạy nhất");
            cboLoaiThongKe.Items.Add("Top 10 mặt hàng có doanh thu cao nhất");
            cboLoaiThongKe.Items.Add("Top 10 mặt hàng có doanh thu thấp nhất");
            cboLoaiThongKe.Items.Add("Top 10 mặt hàng không bán được");
            cboLoaiThongKe.Items.Add("Top 20 mặt hàng bán chạy nhất");
            cboLoaiThongKe.Items.Add("Top 20 mặt hàng có doanh thu cao nhất");
            cboLoaiThongKe.Items.Add("Top 20 mặt hàng có doanh thu thấp nhất");
            cboLoaiThongKe.Items.Add("Top 20 mặt hàng không bán được");
        }

        private void LoadCboTrongKhoang()
        {
            cboTrongKhoang.Items.Clear();
            cboTrongKhoang.Items.Add("1 tháng gần đây");
            cboTrongKhoang.Items.Add("3 tháng gần đây");
            cboTrongKhoang.Items.Add("6 tháng gần đây");
        }

        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboLoaiThongKe.SelectedIndex < 0 || cboTrongKhoang.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn cả loại thống kê và khoảng thời gian!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chartThongKe.Series.Clear();
                    return;
                }

                string loaiThongKe = cboLoaiThongKe.SelectedItem.ToString();
                string khoangThoiGian = cboTrongKhoang.SelectedItem.ToString();

                DateTime ngayBatDau = DateTime.Now;
                if (khoangThoiGian.Contains("1 tháng"))
                    ngayBatDau = DateTime.Now.AddMonths(-1);
                else if (khoangThoiGian.Contains("3 tháng"))
                    ngayBatDau = DateTime.Now.AddMonths(-3);
                else if (khoangThoiGian.Contains("6 tháng"))
                    ngayBatDau = DateTime.Now.AddMonths(-6);

                int topN = loaiThongKe.Contains("20") ? 20 : 10;

                string sql = "";

                if (loaiThongKe.Contains("bán chạy"))
                {
                    sql = $@"
SELECT TOP {topN} ct.Ma_Sp, sp.Ten_Sp, SUM(ct.Soluong_Sp) AS TongSoLuong
FROM CTHD ct
INNER JOIN HoaDon hd ON ct.Ma_Hd = hd.Ma_Hd
INNER JOIN SanPham sp ON ct.Ma_Sp = sp.Ma_Sp
WHERE CAST(hd.Ngay_Hd AS DATE) >= @NgayBatDau
GROUP BY ct.Ma_Sp, sp.Ten_Sp
ORDER BY SUM(ct.Soluong_Sp) DESC";
                }
                else if (loaiThongKe.Contains("doanh thu cao"))
                {
                    sql = $@"
SELECT TOP {topN} ct.Ma_Sp, sp.Ten_Sp, 
       SUM(ct.Soluong_Sp * ct.Dongia_Sp * (1 - ISNULL(ct.Chietkhau_Sp,0))) AS DoanhThu
FROM CTHD ct
INNER JOIN HoaDon hd ON ct.Ma_Hd = hd.Ma_Hd
INNER JOIN SanPham sp ON ct.Ma_Sp = sp.Ma_Sp
WHERE CAST(hd.Ngay_Hd AS DATE) >= @NgayBatDau
GROUP BY ct.Ma_Sp, sp.Ten_Sp
ORDER BY DoanhThu DESC";
                }
                else if (loaiThongKe.Contains("doanh thu thấp"))
                {
                    sql = $@"
SELECT TOP {topN} sp.Ma_Sp, sp.Ten_Sp,
       ISNULL(SUM(ct.Soluong_Sp * ct.Dongia_Sp * (1 - ISNULL(ct.Chietkhau_Sp,0))), 0) AS DoanhThu
FROM SanPham sp
LEFT JOIN CTHD ct ON sp.Ma_Sp = ct.Ma_Sp
LEFT JOIN HoaDon hd ON ct.Ma_Hd = hd.Ma_Hd AND CAST(hd.Ngay_Hd AS DATE) >= @NgayBatDau
GROUP BY sp.Ma_Sp, sp.Ten_Sp
ORDER BY DoanhThu ASC";
                }
                else if (loaiThongKe.Contains("không bán"))
                {
                    sql = $@"
SELECT TOP {topN} sp.Ma_Sp, sp.Ten_Sp,
       ISNULL(SUM(ct.Soluong_Sp), 0) AS TongSoLuong
FROM SanPham sp
LEFT JOIN CTHD ct ON sp.Ma_Sp = ct.Ma_Sp
LEFT JOIN HoaDon hd ON ct.Ma_Hd = hd.Ma_Hd AND CAST(hd.Ngay_Hd AS DATE) >= @NgayBatDau
GROUP BY sp.Ma_Sp, sp.Ten_Sp
HAVING ISNULL(SUM(ct.Soluong_Sp), 0) = 0
ORDER BY sp.Ten_Sp ASC";
                }

                KetNoi kn = new KetNoi();
                SqlParameter[] parameters = { new SqlParameter("@NgayBatDau", ngayBatDau.Date) };
                DataTable dt = kn.LayBang(sql, parameters);

                chartThongKe.Series.Clear();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu thống kê!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                chartThongKe.ChartAreas[0].AxisX.Title = "Mặt hàng";

                if (loaiThongKe.Contains("bán chạy") || loaiThongKe.Contains("không bán"))
                {
                    chartThongKe.ChartAreas[0].AxisY.Title = "Số lượng (cái)";
                    chartThongKe.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
                    chartThongKe.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                }
                else
                {
                    chartThongKe.ChartAreas[0].AxisY.Title = "Doanh thu (đồng)";
                    chartThongKe.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                    chartThongKe.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
                    chartThongKe.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                }

                var series = chartThongKe.Series.Add(loaiThongKe);
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                foreach (DataRow row in dt.Rows)
                {
                    string label = row["Ten_Sp"].ToString();
                    double value = loaiThongKe.Contains("bán chạy") || loaiThongKe.Contains("không bán") ?
                                   Convert.ToDouble(row["TongSoLuong"]) :
                                   Convert.ToDouble(row["DoanhThu"]);
                    series.Points.AddXY(label, value);
                }

                chartThongKe.ChartAreas[0].RecalculateAxesScale();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            cboLoaiThongKe.SelectedIndex = -1;
            cboTrongKhoang.SelectedIndex = -1;
            chartThongKe.Series.Clear();
        }
    }
}
