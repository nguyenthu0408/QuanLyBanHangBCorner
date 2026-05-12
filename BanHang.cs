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
    public partial class BanHang : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        private readonly string caFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BCorner", "Logs", "CaLam.csv");
        public BanHang(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
            string folder = Path.GetDirectoryName(caFile);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            if (!File.Exists(caFile))
                File.WriteAllText(caFile, "Ma_Ca,Ma_Nv,Tg_BatDau,Tg_KetThuc" + Environment.NewLine);
        }

        private void BanHang_Load(object sender, EventArgs e)
        {

        }
        public void LoadFormCon(Form formCon)
        {
            panel1.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            panel1.Controls.Add(formCon);
            formCon.Show();
        }

        private void btnMoCa_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT Ma_Nv FROM TaiKhoan WHERE TenDn = @TenDn";
                var dtNv = kn.LayBang(sql, new System.Data.SqlClient.SqlParameter[]
                {
            new System.Data.SqlClient.SqlParameter("@TenDn", nguoiDangNhap)
                });

                if (dtNv.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string maNv = dtNv.Rows[0]["Ma_Nv"].ToString();
                string sqlCheck = "SELECT TOP 1 Ma_Ca FROM Ca ORDER BY Ma_Ca DESC";
                var dtLastCa = kn.LayDuLieu(sqlCheck);
                if (dtLastCa.Rows.Count > 0)
                {
                    string lastMaCa = dtLastCa.Rows[0]["Ma_Ca"].ToString();

                    string sqlLastCa = "SELECT Tg_KetThuc FROM Ca WHERE Ma_Ca = @MaCa";
                    var dtCa = kn.LayBang(sqlLastCa, new System.Data.SqlClient.SqlParameter[]
                    {
                new System.Data.SqlClient.SqlParameter("@MaCa", lastMaCa)
                    });

                    if (dtCa.Rows.Count > 0 && dtCa.Rows[0]["Tg_KetThuc"] == DBNull.Value)
                    {
                        MessageBox.Show($"Ca trước ({lastMaCa}) chưa kết thúc. Vui lòng kết ca trước khi mở ca mới.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                string newMaCa;
                if (dtLastCa.Rows.Count == 0)
                    newMaCa = "00029";
                else
                {
                    int maCaInt = int.Parse(dtLastCa.Rows[0]["Ma_Ca"].ToString()) + 1;
                    newMaCa = maCaInt.ToString("D5");
                }

                DateTime tgBatDau = DateTime.Now;
                string sqlInsertCa = @"
            INSERT INTO Ca(Ma_Ca, Ma_Nv, Tg_BatDau, Tg_KetThuc, DoanhThu)
            VALUES(@MaCa, @MaNv, @TgBatDau, @TgKetThuc, @DoanhThu)";

                kn.ThucThi(sqlInsertCa, new Dictionary<string, object>
        {
            { "@MaCa", newMaCa },
            { "@MaNv", maNv },
            { "@TgBatDau", tgBatDau },
            { "@TgKetThuc", DBNull.Value }, 
            { "@DoanhThu", DBNull.Value }   
        });

                LogHelper.WriteLog($"Mở ca mới: Ma_Ca={newMaCa}, Ma_Nv={maNv}, Tg_BatDau={tgBatDau}, Tg_KetThuc=NULL, DoanhThu=NULL");

                MessageBox.Show($"Đã mở ca mới: {newMaCa}\nNhân viên: {maNv}\nThời gian bắt đầu: {tgBatDau:HH:mm:ss}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ThanhToan frmThanhToan = new ThanhToan(nguoiDangNhap);
                LoadFormCon(frmThanhToan);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi khi mở ca: " + ex.Message);
            }
        }

        private void kếtCaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string sqlCa = "SELECT TOP 1 Ma_Ca FROM Ca WHERE Tg_KetThuc IS NULL ORDER BY Ma_Ca DESC";
                DataTable dtCa = kn.LayDuLieu(sqlCa);

                if (dtCa.Rows.Count == 0)
                {
                    MessageBox.Show("Hiện không có ca nào đang mở!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maCa = dtCa.Rows[0]["Ma_Ca"].ToString();
                string sqlHoaDon = "SELECT Tongtien_Hd, Pttt_Hd FROM HoaDon WHERE Ma_Ca = @MaCa";
                DataTable dtHoaDon = kn.LayBang(sqlHoaDon, new SqlParameter[] { new SqlParameter("@MaCa", maCa) });
                decimal tienMat = 0, chuyenKhoan = 0, the = 0, momo = 0;

                foreach (DataRow row in dtHoaDon.Rows)
                {
                    string pttt = row["Pttt_Hd"].ToString().Trim();
                    decimal tong = row["Tongtien_Hd"] != DBNull.Value ? Convert.ToDecimal(row["Tongtien_Hd"]) : 0;

                    switch (pttt)
                    {
                        case "Tiền mặt":
                            tienMat += tong;
                            break;
                        case "Chuyển khoản":
                            chuyenKhoan += tong;
                            break;
                        case "Thẻ":
                            the += tong;
                            break;
                        case "MoMo":
                            momo += tong;
                            break;
                        default:
                            break;
                    }
                }

                string sqlSanPham = @"
            SELECT sp.Ten_Sp, SUM(ct.Soluong_Sp) AS SoLuongDaBan
            FROM CTHD ct
            INNER JOIN HoaDon hd ON ct.Ma_Hd = hd.Ma_Hd
            INNER JOIN SanPham sp ON ct.Ma_Sp = sp.Ma_Sp
            WHERE hd.Ma_Ca = @MaCa
            GROUP BY sp.Ten_Sp";

                DataTable dtSanPham = kn.LayBang(sqlSanPham, new SqlParameter[] { new SqlParameter("@MaCa", maCa) });

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Doanh thu ca {maCa}:");
                sb.AppendLine($"Tiền mặt: {tienMat:N0}");
                sb.AppendLine($"Chuyển khoản: {chuyenKhoan:N0}");
                sb.AppendLine($"Thẻ: {the:N0}");
                sb.AppendLine($"MoMo: {momo:N0}");
                sb.AppendLine();
                sb.AppendLine("Sản phẩm đã bán:");
                foreach (DataRow row in dtSanPham.Rows)
                {
                    sb.AppendLine($"{row["Ten_Sp"]}: {row["SoLuongDaBan"]}");
                }
                sb.AppendLine();
                sb.AppendLine("Bạn có chắc muốn kết ca không?");

                DialogResult dr = MessageBox.Show(sb.ToString(), "Xác nhận kết ca", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    decimal tongDoanhThu = tienMat + chuyenKhoan + the + momo;

                    string sqlUpdateCa = "UPDATE Ca SET DoanhThu=@DoanhThu, Tg_KetThuc=@TgKetThuc WHERE Ma_Ca=@MaCa";
                    kn.ThucThi(sqlUpdateCa, new SqlParameter[]
                    {
                new SqlParameter("@DoanhThu", tongDoanhThu),
                new SqlParameter("@TgKetThuc", DateTime.Now),
                new SqlParameter("@MaCa", maCa)
                    });

                    MessageBox.Show($"Kết ca thành công!\nTổng doanh thu: {tongDoanhThu:N0}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Kết ca: Ma_Ca={maCa}, DoanhThu={tongDoanhThu}, Tg_KetThuc={DateTime.Now}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kết ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {
            try
            {
                QuanLyKH frmQLKH = new QuanLyKH(nguoiDangNhap);
                frmQLKH.Show(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form Quản lý khách hàng: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi khi mở form Quản lý khách hàng: " + ex.Message);
            }
        }

        private void btnTimKiemKH_Click(object sender, EventArgs e)
        {
            try
            {
                QuanLyKH frmQLKH = new QuanLyKH(nguoiDangNhap);
                frmQLKH.Show(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form Quản lý khách hàng: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi khi mở form Quản lý khách hàng: " + ex.Message);
            }
        }

        private void tìmKiếmSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                TimKiemSP frmQLKH = new TimKiemSP();
                frmQLKH.Show(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form Tìm kiếm sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi khi mở form Tìm kiếm sản phẩm: " + ex.Message);
            }
        }

        private void btnTKHD_Click(object sender, EventArgs e)
        {
            
        }
    }
}
