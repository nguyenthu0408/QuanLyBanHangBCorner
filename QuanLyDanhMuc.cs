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
    public partial class QuanLyDanhMuc : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLyDanhMuc(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void QuanLyDanhMuc_Load(object sender, EventArgs e)
        {
            txtSLSP.Text = "0";
            txtSLSP.ReadOnly = true; 
            txtSLSP.BackColor = Color.MistyRose; 
            txtSLSP.ForeColor = Color.Gray; 
            HienThiDanhSachDM();
            DataTable dt = kn.LayDuLieu("SELECT Ma_Dm, Ten_Dm FROM DMSanPham");
            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                maList.Add(r["Ma_Dm"].ToString());
            txtTKMaDM.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaDM.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaDM.AutoCompleteCustomSource = maList;

            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                tenList.Add(r["Ten_Dm"].ToString());
            txtTKTenDM.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKTenDM.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKTenDM.AutoCompleteCustomSource = tenList;
        }
        private void HienThiDanhSachDM()
        {
            try
            {
                string sql =
    "SELECT DM.Ma_Dm AS [Mã danh mục], " +
    "DM.Ten_Dm AS [Tên danh mục], " +
    "DM.Mota_Dm AS [Mô tả], " +
    "COUNT(SP.Ma_Sp) AS [Số lượng SP] " +
    "FROM DMSanPham DM " +
    "LEFT JOIN SanPham SP ON DM.Ma_Dm = SP.Ma_Dm " +
    "GROUP BY DM.Ma_Dm, DM.Ten_Dm, DM.Mota_Dm";


                DataTable dt = kn.LayDuLieu(sql);
                dgvDSDM.DataSource = dt;

                dgvDSDM.DataSource = dt;
                dgvDSDM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvDSDM.Columns["Mã danh mục"].Width = 150;
                dgvDSDM.Columns["Tên danh mục"].Width = 200;
                dgvDSDM.Columns["Mô tả"].Width = 860;
                dgvDSDM.Columns["Số lượng SP"].Width = 117;
                dgvDSDM.MultiSelect = false;
                dgvDSDM.ReadOnly = true;
                dgvDSDM.AllowUserToAddRows = false;
                dgvDSDM.AllowUserToResizeRows = false;
                dgvDSDM.RowHeadersVisible = false;

                dgvDSDM.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSDM.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSDM.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSDM.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSDM.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSDM.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSDM.Columns["Số lượng SP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSDM.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSDM.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSDM.DefaultCellStyle.SelectionForeColor = Color.Black;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách danh mục: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maDm = txtMaDM.Text.Trim();
                string tenDm = txtTenDM.Text.Trim();
                string mota = txtMoTaDM.Text.Trim();

                if (string.IsNullOrWhiteSpace(maDm))
                {
                    MessageBox.Show("Vui lòng nhập mã danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaDM.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(tenDm))
                {
                    MessageBox.Show("Vui lòng nhập tên danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDM.Focus();
                    return;
                }

                string sqlKiemTra = "SELECT COUNT(*) FROM DMSanPham WHERE Ma_Dm = @Ma";
                SqlParameter[] tsKiemTra = { new SqlParameter("@Ma", maDm) };
                DataTable dtKiemTra = kn.LayDuLieu(sqlKiemTra, tsKiemTra);

                if (dtKiemTra.Rows.Count > 0 && Convert.ToInt32(dtKiemTra.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Mã danh mục đã tồn tại. Vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaDM.Focus();
                    return;
                }

                string sql = "INSERT INTO DMSanPham (Ma_Dm, Ten_Dm, Mota_Dm) VALUES (@Ma, @Ten, @Mota)";
                SqlParameter[] thamSo =
                {
            new SqlParameter("@Ma", maDm),
            new SqlParameter("@Ten", tenDm),
            new SqlParameter("@Mota", string.IsNullOrEmpty(mota) ? (object)DBNull.Value : mota)
        };

                int soDong = kn.ThucThiKhongTraVe(sql, thamSo);

                if (soDong > 0)
                {
                    MessageBox.Show("Thêm danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] đã thêm danh mục: {maDm} - {tenDm}, Mô tả: {(string.IsNullOrEmpty(mota) ? "Không có" : mota)}");

                    txtMaDM.Clear();
                    txtTenDM.Clear();
                    txtMoTaDM.Clear();
                    txtSLSP.Text = "0";
                    txtSLSP.ReadOnly = true; 
                    txtSLSP.BackColor = Color.MistyRose; 
                    txtSLSP.ForeColor = Color.Gray; 
                    HienThiDanhSachDM();
                }
                else
                {
                    MessageBox.Show("Không thể thêm danh mục. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDM.Text))
            {
                MessageBox.Show("Vui lòng chọn một danh mục để xóa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDm = txtMaDM.Text.Trim();
            string tenDm = txtTenDM.Text.Trim();

            try
            {
                string sqlKiemTraSP = "SELECT COUNT(*) FROM SanPham WHERE Ma_Dm = @Ma";
                SqlParameter[] p1 = { new SqlParameter("@Ma", maDm) };
                object kq = kn.ThucThiCoTraVe(sqlKiemTraSP, p1);
                int soSP = (kq != DBNull.Value) ? Convert.ToInt32(kq) : 0;

                if (soSP > 0)
                {
                    MessageBox.Show($"Không thể xóa! Danh mục '{tenDm}' hiện có {soSP} sản phẩm trong bảng Sản phẩm.",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa danh mục '{tenDm}' không?",
                                                  "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No)
                    return;

                SqlParameter[] p2 = { new SqlParameter("@Ma", maDm) };

                string sqlXoa = "DELETE FROM DMSanPham WHERE Ma_Dm = @Ma";
                int soDong = kn.ThucThiKhongTraVe(sqlXoa, p2);

                if (soDong > 0)
                {
                    MessageBox.Show("Xóa danh mục thành công!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] đã xóa danh mục: {maDm} - {tenDm}");
                    txtMaDM.Clear();
                    txtTenDM.Clear();
                    txtMoTaDM.Clear();
                    txtSLSP.Clear();
                    txtSLSP.Text = "0";
                    txtSLSP.ReadOnly = true;
                    txtSLSP.BackColor = Color.MistyRose; 
                    txtSLSP.ForeColor = Color.Gray;
                    HienThiDanhSachDM();
                }
                else
                {
                    MessageBox.Show("Không thể xóa danh mục. Vui lòng thử lại!",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa danh mục: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDSDM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDSDM.Rows[e.RowIndex];

                txtMaDM.Text = row.Cells["Mã danh mục"].Value?.ToString() ?? "";
                txtTenDM.Text = row.Cells["Tên danh mục"].Value?.ToString() ?? "";
                txtMoTaDM.Text = row.Cells["Mô tả"].Value?.ToString() ?? "";

                try
                {
                    string maDM = txtMaDM.Text.Trim();
                    string sqlSL = "SELECT COUNT(Ma_Sp) FROM SanPham WHERE Ma_Dm = @MaDM";
                    SqlParameter[] p = { new SqlParameter("@MaDM", maDM) };

                    object kq = kn.ThucThiCoTraVe(sqlSL, p);
                    int soLuong = (kq != DBNull.Value) ? Convert.ToInt32(kq) : 0;

                    txtSLSP.Text = soLuong.ToString();
                    txtSLSP.ReadOnly = true; 
                    txtSLSP.BackColor = Color.MistyRose;
                    txtSLSP.ForeColor = Color.Gray;
                    LoadSanPhamTheoDM(maDM);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tính số lượng sản phẩm: " + ex.Message,
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDM.Text))
            {
                MessageBox.Show("Vui lòng chọn một danh mục để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMoi = txtMaDM.Text.Trim();
            string tenMoi = txtTenDM.Text.Trim();
            string motaMoi = txtMoTaDM.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMoi))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDM.Focus();
                return;
            }

            try
            {
                string sqlCheck = "SELECT Ma_Dm, Ten_Dm, Mota_Dm FROM DMSanPham WHERE Ma_Dm = @MaCu";
                SqlParameter[] p1 = { new SqlParameter("@MaCu", maMoi) };
                DataTable dtOld = kn.LayDuLieu(sqlCheck, p1);

                if (dtOld.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy danh mục để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow oldRow = dtOld.Rows[0];
                string maCu = oldRow["Ma_Dm"].ToString();
                string tenCu = oldRow["Ten_Dm"].ToString();
                string motaCu = oldRow["Mota_Dm"].ToString();

                if (maCu != maMoi)
                {
                    string sqlCheckTrung = "SELECT COUNT(*) FROM DMSanPham WHERE Ma_Dm = @MaMoi";
                    SqlParameter[] p2 = { new SqlParameter("@MaMoi", maMoi) };
                    object kq = kn.ThucThiCoTraVe(sqlCheckTrung, p2);
                    int count = (kq != DBNull.Value) ? Convert.ToInt32(kq) : 0;
                    if (count > 0)
                    {
                        MessageBox.Show("Mã danh mục mới đã tồn tại! Vui lòng chọn mã khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (maCu == maMoi && tenCu == tenMoi && motaCu == motaMoi)
                {
                    MessageBox.Show("Bạn chưa thay đổi nội dung nào để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn sửa danh mục '{maCu}' không?",
                    "Xác nhận sửa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (confirm == DialogResult.No)
                    return;

                string sqlUpdate = "UPDATE DMSanPham SET Ma_Dm = @MaMoi, Ten_Dm = @Ten, Mota_Dm = @Mota WHERE Ma_Dm = @MaCu";
                SqlParameter[] p3 =
                {
            new SqlParameter("@MaMoi", maMoi),
            new SqlParameter("@Ten", tenMoi),
            new SqlParameter("@Mota", string.IsNullOrEmpty(motaMoi) ? (object)DBNull.Value : motaMoi),
            new SqlParameter("@MaCu", maCu)
        };

                int soDong = kn.ThucThiKhongTraVe(sqlUpdate, p3);

                if (soDong > 0)
                {
                    MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] đã sửa danh mục '{maCu}' → '{maMoi}': " +
                                       $"Tên: '{tenCu}' → '{tenMoi}', " +
                                       $"Mô tả: '{motaCu}' → '{motaMoi}'");

                    HienThiDanhSachDM();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật danh mục. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadSanPhamTheoDM(string maDM)
        {
            try
            {
                string sql =
                    "SELECT " +
                    "Ma_Sp AS [Mã SP], " +
                    "Ten_Sp AS [Tên SP], " +
                    "Mausac_Sp AS [Màu sắc], " +
                    "Dvt_Sp AS [ĐVT], " +
                    "Slton_Sp AS [SL tồn], " +
                    "Giaban_Sp AS [Giá bán], " +
                    "Mota_Sp AS [Mô tả], " +
                    "TrangThai AS [Còn hàng], " +
                    "TinhTrangKD AS [Đang kinh doanh] " +
                    "FROM SanPham WHERE Ma_Dm = @Ma";

                SqlParameter[] pr =
                {
            new SqlParameter("@Ma", maDM)
        };

                DataTable dt = kn.LayDuLieu(sql, pr);
                dgvDSSP.DataSource = dt;

                dgvDSSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvDSSP.Columns["Mã SP"].Width = 130;
                dgvDSSP.Columns["Tên SP"].Width = 302;
                dgvDSSP.Columns["Màu sắc"].Width = 95;
                dgvDSSP.Columns["ĐVT"].Width = 60;
                dgvDSSP.Columns["SL tồn"].Width = 76;
                dgvDSSP.Columns["Giá bán"].Width = 90;
                dgvDSSP.Columns["Mô tả"].Width = 337;
                dgvDSSP.Columns["Còn hàng"].Width = 100;
                dgvDSSP.Columns["Đang kinh doanh"].Width = 135;

                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Format = "N0";
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Format = "N0";
                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.MultiSelect = false;
                dgvDSSP.ReadOnly = true;
                dgvDSSP.AllowUserToAddRows = false;
                dgvDSSP.AllowUserToResizeRows = false;
                dgvDSSP.RowHeadersVisible = false;

                dgvDSSP.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);

                dgvDSSP.DefaultCellStyle.Font = new Font("Times New Roman", 11);
                dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message);
            }
        }

        private void btnTimDM_Click(object sender, EventArgs e)
        {
            
        }

        private void btnTimDM_Click_1(object sender, EventArgs e)
        {
            try
            {
                string madm = txtTKMaDM.Text.Trim();
                string tendm = txtTKTenDM.Text.Trim();

                if (string.IsNullOrEmpty(madm) && string.IsNullOrEmpty(tendm))
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // SQL tìm kiếm danh mục kèm số lượng sản phẩm
                string sql = "SELECT DM.Ma_Dm AS [Mã danh mục], " +
                             "DM.Ten_Dm AS [Tên danh mục], " +
                             "DM.Mota_Dm AS [Mô tả], " +
                             "COUNT(SP.Ma_Sp) AS [Số lượng SP] " +
                             "FROM DMSanPham DM " +
                             "LEFT JOIN SanPham SP ON DM.Ma_Dm = SP.Ma_Dm " +
                             "WHERE 1=1 ";

                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrEmpty(madm))
                {
                    sql += " AND DM.Ma_Dm LIKE @Ma";
                    parameters.Add(new SqlParameter("@Ma", "%" + madm + "%"));
                }
                if (!string.IsNullOrEmpty(tendm))
                {
                    sql += " AND DM.Ten_Dm LIKE @Ten";
                    parameters.Add(new SqlParameter("@Ten", "%" + tendm + "%"));
                }

                sql += " GROUP BY DM.Ma_Dm, DM.Ten_Dm, DM.Mota_Dm";

                DataTable dt = kn.LayDuLieu(sql, parameters.ToArray());
                dgvDSDM.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy danh mục nào phù hợp với tiêu chí tìm kiếm!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvDSDM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvDSDM.Columns["Mã danh mục"].Width = 150;
                dgvDSDM.Columns["Tên danh mục"].Width = 217;
                dgvDSDM.Columns["Mô tả"].Width = 860;
                dgvDSDM.Columns["Số lượng SP"].Width = 117;

                dgvDSDM.Columns["Số lượng SP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgvDSDM.MultiSelect = false;
                dgvDSDM.ReadOnly = true;
                dgvDSDM.AllowUserToAddRows = false;
                dgvDSDM.AllowUserToResizeRows = false;
                dgvDSDM.RowHeadersVisible = false;

                dgvDSDM.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSDM.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSDM.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSDM.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSDM.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSDM.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSDM.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSDM.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSDM.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResetFormDM()
        {
            txtMaDM.Clear();
            txtTenDM.Clear();
            txtMoTaDM.Clear();
            txtSLSP.Text = "0";

            txtSLSP.ReadOnly = true;
            txtSLSP.BackColor = Color.MistyRose;
            txtSLSP.ForeColor = Color.Gray;

            HienThiDanhSachDM();
            DataTable dt = kn.LayDuLieu("SELECT Ma_Dm, Ten_Dm FROM DMSanPham");

            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
            {
                maList.Add(r["Ma_Dm"].ToString());
                tenList.Add(r["Ten_Dm"].ToString());
            }

            txtTKMaDM.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaDM.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaDM.AutoCompleteCustomSource = maList;

            txtTKTenDM.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKTenDM.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKTenDM.AutoCompleteCustomSource = tenList;
            dgvDSSP.DataSource = null;
        }
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            ResetFormDM();
        }
    }
}
