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
    public partial class QuanLyNCC : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLyNCC(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void QuanLyNCC_Load(object sender, EventArgs e)
        {
            string maMoi = TaoMaNCCMoi();
            txtMaNCC.Text = maMoi;
            txtMaNCC.ReadOnly = true; 
            txtMaNCC.BackColor = Color.MistyRose; 
            txtMaNCC.ForeColor = Color.Gray; 
            chkHopTac.Checked = true;
            HienThiDanhSachNCC();
            DataTable dt = kn.LayDuLieu("SELECT Ma_Ncc, Ten_Ncc, Sdt_Ncc FROM NCC");
            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                maList.Add(r["Ma_Ncc"].ToString());
            txtTKMaNCC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaNCC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaNCC.AutoCompleteCustomSource = maList;
            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                tenList.Add(r["Ten_Ncc"].ToString());
            txtTKTenNCC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKTenNCC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKTenNCC.AutoCompleteCustomSource = tenList;
            AutoCompleteStringCollection sdtList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                sdtList.Add(r["Sdt_Ncc"].ToString());
            txtTKSDTNCC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKSDTNCC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKSDTNCC.AutoCompleteCustomSource = sdtList;
        }
        private void HienThiDanhSachNCC()
        {
            try
            {
                string sql = "SELECT Ma_Ncc AS [Mã NCC], Ten_Ncc AS [Tên NCC], Diachi_Ncc AS [Địa chỉ], " +
                             "Sdt_Ncc AS [SĐT], " +
                             "CASE WHEN Tinhtrang_Hoptac = 1 THEN N'Đang hợp tác' ELSE N'Ngừng hợp tác' END AS [Tình trạng] " +
                             "FROM NCC";

                DataTable dt = kn.LayDuLieu(sql);
                dgvDSNCC.DataSource = dt;
                dgvDSNCC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvDSNCC.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

                dgvDSNCC.Columns["Mã NCC"].Width = 80;
                dgvDSNCC.Columns["SĐT"].Width = 120;
                dgvDSNCC.Columns["Tên NCC"].Width = 397;
                dgvDSNCC.Columns["Địa chỉ"].Width = 600;
                dgvDSNCC.Columns["Tình trạng"].Width = 130;
                dgvDSNCC.MultiSelect = false;
                dgvDSNCC.ReadOnly = true;
                dgvDSNCC.AllowUserToAddRows = false;
                dgvDSNCC.AllowUserToResizeRows = false;
                dgvDSNCC.RowHeadersVisible = false;
                dgvDSNCC.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSNCC.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSNCC.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDSNCC.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSNCC.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSNCC.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSNCC.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSNCC.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSNCC.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhà cung cấp: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string TaoMaNCCMoi()
        {
            try
            {
                string sql = "SELECT MAX(Ma_NCC) FROM NCC";
                object ketQua = kn.ThucThiCoTraVe(sql);

                if (ketQua == DBNull.Value || ketQua == null)
                {
                    return "NCC00001";
                }

                string maCu = ketQua.ToString();
                int so = int.Parse(maCu.Substring(3)); 
                so++; 
                return "NCC" + so.ToString("D5"); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã NCC mới: " + ex.Message);
                return "NCC00001";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDCNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDCNCC.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSDTNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDTNCC.Focus();
                return;
            }

            string maNCC = txtMaNCC.Text.Trim();
            string tenNCC = txtTenNCC.Text.Trim();
            string diaChi = txtDCNCC.Text.Trim();
            string sdt = txtSDTNCC.Text.Trim();
            bool hopTac = chkHopTac.Checked;

            try
            {
                string sql = "INSERT INTO NCC (Ma_Ncc, Ten_Ncc, Diachi_Ncc, Sdt_Ncc, Tinhtrang_Hoptac) " +
                             "VALUES (@Ma, @Ten, @DiaChi, @SDT, @HopTac)";

                SqlParameter[] thamSo =
                {
            new SqlParameter("@Ma", maNCC),
            new SqlParameter("@Ten", tenNCC),
            new SqlParameter("@DiaChi", diaChi),
            new SqlParameter("@SDT", sdt),
            new SqlParameter("@HopTac", hopTac)
        };

                KetNoi kn = new KetNoi();
                int soDong = kn.ThucThiKhongTraVe(sql, thamSo);

                if (soDong > 0)
                {
                    MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] đã thêm nhà cung cấp: {maNCC} - {tenNCC}, Địa chỉ: {diaChi}, SĐT: {sdt}, Hợp tác: {hopTac}");

                    txtMaNCC.Text = TaoMaNCCMoi();

                    txtTenNCC.Clear();
                    txtDCNCC.Clear();
                    txtSDTNCC.Clear();
                    chkHopTac.Checked = true;

                    txtMaNCC.ForeColor = Color.Gray;
                    txtMaNCC.BackColor = Color.MistyRose;
                    txtMaNCC.ReadOnly = true;

                    HienThiDanhSachNCC();
                }
                else
                {
                    MessageBox.Show("Không thể thêm nhà cung cấp. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDSNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDSNCC.Rows[e.RowIndex];

                txtMaNCC.Text = row.Cells["Mã NCC"].Value?.ToString() ?? "";
                txtTenNCC.Text = row.Cells["Tên NCC"].Value?.ToString() ?? "";
                txtDCNCC.Text = row.Cells["Địa chỉ"].Value?.ToString() ?? "";
                txtSDTNCC.Text = row.Cells["SĐT"].Value?.ToString() ?? "";

                string tinhTrang = row.Cells["Tình trạng"].Value?.ToString() ?? "";
                chkHopTac.Checked = tinhTrang.Contains("Đang");

                txtMaNCC.ReadOnly = true;
                txtMaNCC.BackColor = Color.MistyRose;
                txtMaNCC.ForeColor = Color.Gray;
                string maNCC = txtMaNCC.Text;
                LoadSanPhamTheoNCC(maNCC);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn sửa thông tin nhà cung cấp này?",
                                                  "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            string maNCC = txtMaNCC.Text.Trim();
            string tenNCC = txtTenNCC.Text.Trim();
            string diaChi = txtDCNCC.Text.Trim();
            string sdt = txtSDTNCC.Text.Trim();
            bool hopTac = chkHopTac.Checked;

            try
            {
                string sqlCheck = "SELECT Ten_Ncc, Diachi_Ncc, Sdt_Ncc, Tinhtrang_Hoptac FROM NCC WHERE Ma_Ncc = @Ma";
                SqlParameter[] p1 = { new SqlParameter("@Ma", maNCC) };
                DataTable dtOld = kn.LayDuLieu(sqlCheck, p1);

                if (dtOld.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow oldRow = dtOld.Rows[0];
                string tenCu = oldRow["Ten_Ncc"].ToString();
                string diaChiCu = oldRow["Diachi_Ncc"].ToString();
                string sdtCu = oldRow["Sdt_Ncc"].ToString();
                bool hopTacCu = Convert.ToBoolean(oldRow["Tinhtrang_Hoptac"]);

                if (tenNCC == tenCu && diaChi == diaChiCu && sdt == sdtCu && hopTac == hopTacCu)
                {
                    MessageBox.Show("Bạn chưa thay đổi nội dung nào để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string sqlUpdate = "UPDATE NCC " +
                                   "SET Ten_Ncc = @Ten, Diachi_Ncc = @DiaChi, Sdt_Ncc = @SDT, Tinhtrang_Hoptac = @HopTac " +
                                   "WHERE Ma_Ncc = @Ma";

                SqlParameter[] p2 =
                {
            new SqlParameter("@Ten", tenNCC),
            new SqlParameter("@DiaChi", diaChi),
            new SqlParameter("@SDT", sdt),
            new SqlParameter("@HopTac", hopTac),
            new SqlParameter("@Ma", maNCC)
        };

                int soDong = kn.ThucThiKhongTraVe(sqlUpdate, p2);

                if (soDong > 0)
                {
                    MessageBox.Show("Cập nhật thông tin nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] đã sửa NCC {maNCC}: " +
                                       $"Tên: '{tenCu}' → '{tenNCC}', " +
                                       $"Địa chỉ: '{diaChiCu}' → '{diaChi}', " +
                                       $"SĐT: '{sdtCu}' → '{sdt}', " +
                                       $"Hợp tác: '{hopTacCu}' → '{hopTac}'");

                    HienThiDanhSachNCC();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật nhà cung cấp. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNCC = txtMaNCC.Text.Trim();
            string tenNCC = txtTenNCC.Text.Trim();

            try
            {
                string sqlCheck = "SELECT COUNT(*) FROM SanPham WHERE Ma_Ncc = @Ma";
                SqlParameter[] checkParam =
                {
            new SqlParameter("@Ma", maNCC)
        };

                int soSanPham = (int)kn.ThucThiTraVeGiaTri(sqlCheck, checkParam); // Hàm này trả về 1 giá trị (int)

                if (soSanPham > 0)
                {
                    MessageBox.Show($"Không thể xóa nhà cung cấp '{tenNCC}' (Mã: {maNCC}) vì vẫn còn {soSanPham} sản phẩm thuộc nhà cung cấp này!",
                                    "Cảnh báo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhà cung cấp '{tenNCC}' (Mã: {maNCC}) không?",
                                                       "Xác nhận xóa",
                                                       MessageBoxButtons.YesNo,
                                                       MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                    return;

                string sqlDelete = "DELETE FROM NCC WHERE Ma_Ncc = @Ma";
                SqlParameter[] p =
                {
            new SqlParameter("@Ma", maNCC)
        };

                int soDong = kn.ThucThiKhongTraVe(sqlDelete, p);

                if (soDong > 0)
                {
                    MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] đã xóa nhà cung cấp {maNCC} - {tenNCC}");

                    HienThiDanhSachNCC();

                    txtMaNCC.Clear();
                    txtTenNCC.Clear();
                    txtDCNCC.Clear();
                    txtSDTNCC.Clear();
                    chkHopTac.Checked = false;
                }
                else
                {
                    MessageBox.Show("Không thể xóa nhà cung cấp. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKQTK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dgvDSNCC.Rows[e.RowIndex].Cells["Mã NCC"].Value != null)
                {
                    DataGridViewRow row = dgvDSNCC.Rows[e.RowIndex];

                    txtMaNCC.Text = row.Cells["Mã NCC"].Value.ToString();
                    txtTenNCC.Text = row.Cells["Tên NCC"].Value.ToString();
                    txtDCNCC.Text = row.Cells["Địa chỉ"].Value.ToString();
                    txtSDTNCC.Text = row.Cells["SĐT"].Value.ToString();

                    string tinhTrang = row.Cells["Tình trạng"].Value.ToString();
                    chkHopTac.Checked = tinhTrang == "Đang hợp tác";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị thông tin nhà cung cấp: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimNCC_Click_1(object sender, EventArgs e)
        {
            try
            {
                string maNCC = txtTKMaNCC.Text.Trim();
                string tenNCC = txtTKTenNCC.Text.Trim();
                string sdt = txtTKSDTNCC.Text.Trim();

                bool locTheoHopTac = chkTKHopTac.Checked;

                string sql = "SELECT Ma_Ncc AS [Mã NCC], Ten_Ncc AS [Tên NCC], Diachi_Ncc AS [Địa chỉ], " +
                             "Sdt_Ncc AS [SĐT], " +
                             "CASE WHEN Tinhtrang_Hoptac = 1 THEN N'Đang hợp tác' ELSE N'Ngừng hợp tác' END AS [Tình trạng] " +
                             "FROM NCC WHERE 1=1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrEmpty(maNCC))
                {
                    sql += " AND Ma_Ncc LIKE @Ma";
                    parameters.Add(new SqlParameter("@Ma", "%" + maNCC + "%"));
                }
                if (!string.IsNullOrEmpty(tenNCC))
                {
                    sql += " AND Ten_Ncc LIKE @Ten";
                    parameters.Add(new SqlParameter("@Ten", "%" + tenNCC + "%"));
                }
                if (!string.IsNullOrEmpty(sdt))
                {
                    sql += " AND Sdt_Ncc LIKE @SDT";
                    parameters.Add(new SqlParameter("@SDT", "%" + sdt + "%"));
                }

                if (locTheoHopTac)
                {
                    sql += " AND Tinhtrang_Hoptac = 1";
                }

                if (string.IsNullOrEmpty(maNCC) && string.IsNullOrEmpty(tenNCC) &&
                    string.IsNullOrEmpty(sdt) && !locTheoHopTac)
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = kn.LayDuLieu(sql, parameters.ToArray());
                dgvDSNCC.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp nào phù hợp với tiêu chí tìm kiếm!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvDSNCC.DataSource = dt;
                dgvDSNCC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvDSNCC.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

                dgvDSNCC.Columns["Mã NCC"].Width = 80;
                dgvDSNCC.Columns["Tên NCC"].Width = 397;
                dgvDSNCC.Columns["SĐT"].Width = 120;
                dgvDSNCC.Columns["Địa chỉ"].Width = 600;
                dgvDSNCC.Columns["Tình trạng"].Width = 148;
                dgvDSNCC.MultiSelect = false;
                dgvDSNCC.ReadOnly = true;
                dgvDSNCC.AllowUserToAddRows = false;
                dgvDSNCC.AllowUserToResizeRows = false;
                dgvDSNCC.RowHeadersVisible = false;

                dgvDSNCC.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSNCC.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSNCC.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSNCC.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSNCC.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSNCC.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                dgvDSNCC.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSNCC.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSNCC.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResetForm()
        {
            txtTenNCC.Clear();
            txtDCNCC.Clear();
            txtSDTNCC.Clear();
            txtTKMaNCC.Clear();
            txtTKTenNCC.Clear();
            txtTKSDTNCC.Clear();
            chkTKHopTac.Checked = false;
            chkHopTac.Checked = true;
            txtMaNCC.Text = TaoMaNCCMoi();
            txtMaNCC.ReadOnly = true;
            txtMaNCC.BackColor = Color.MistyRose;
            txtMaNCC.ForeColor = Color.Gray;
            HienThiDanhSachNCC();
            LoadAutoComplete();
            dgvDSSP.DataSource = null;
        }
        private void LoadAutoComplete()
        {
            DataTable dt = kn.LayDuLieu("SELECT Ma_Ncc, Ten_Ncc, Sdt_Ncc FROM NCC");

            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            AutoCompleteStringCollection sdtList = new AutoCompleteStringCollection();

            foreach (DataRow r in dt.Rows)
            {
                maList.Add(r["Ma_Ncc"].ToString());
                tenList.Add(r["Ten_Ncc"].ToString());
                sdtList.Add(r["Sdt_Ncc"].ToString());
            }

            txtTKMaNCC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaNCC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaNCC.AutoCompleteCustomSource = maList;

            txtTKTenNCC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKTenNCC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKTenNCC.AutoCompleteCustomSource = tenList;

            txtTKSDTNCC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKSDTNCC.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKSDTNCC.AutoCompleteCustomSource = sdtList;
        }
        private void LoadSanPhamTheoNCC(string maNCC)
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
                    "Ma_Dm AS [Mã danh mục], " +
                    "TrangThai AS [Còn hàng], " +
                    "TinhTrangKD AS [Đang kinh doanh] " +
                    "FROM SanPham WHERE Ma_Ncc = @Ma";

                SqlParameter[] pr =
                {
            new SqlParameter("@Ma", maNCC)
        };

                DataTable dt = kn.LayDuLieu(sql, pr);
                dgvDSSP.DataSource = dt;
                dgvDSSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvDSSP.Columns["Mã SP"].Width = 80;
                dgvDSSP.Columns["Tên SP"].Width = 220;      
                dgvDSSP.Columns["Màu sắc"].Width = 100;
                dgvDSSP.Columns["ĐVT"].Width = 60;
                dgvDSSP.Columns["SL tồn"].Width = 76;
                dgvDSSP.Columns["Giá bán"].Width = 90;
                dgvDSSP.Columns["Mô tả"].Width = 337;
                dgvDSSP.Columns["Còn hàng"].Width = 100;
                dgvDSSP.Columns["Đang kinh doanh"].Width = 135;
                dgvDSSP.Columns["Mã danh mục"].Width = 130;

                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Format = "N0";
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Format = "N0";
                dgvDSSP.MultiSelect = false;
                dgvDSSP.ReadOnly = true;
                dgvDSSP.AllowUserToAddRows = false;
                dgvDSSP.AllowUserToResizeRows = false;
                dgvDSSP.RowHeadersVisible = false;

                dgvDSSP.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSSP.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSSP.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSSP.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSSP.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSSP.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
