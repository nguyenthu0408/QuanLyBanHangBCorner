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
    public partial class QuanLyNV : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLyNV(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void QuanLyNV_Load(object sender, EventArgs e)
        {
            dtpNgaySinhNV.Format = DateTimePickerFormat.Custom;
            dtpNgaySinhNV.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinhNV.ShowUpDown = false; 
            dtpNgaySinhNV.Value = DateTime.Today; 
            LoadGoiYMaNV();
            LoadGoiYTenNV();
            LoadChucVuNV();
            LoadTinhTrangLamViec();
            LoadDanhSachNhanVien();
            txtMaNV.ReadOnly = true; 
            txtMaNV.BackColor = Color.MistyRose; 
            txtMaNV.ForeColor = Color.Gray; 
            chkDangLamViec.Checked = true;
            LoadGioiTinhNV();
        }
        private void LoadGioiTinhNV()
        {
            try
            {
                cboGioiTinhNV.Items.Clear();
                cboGioiTinhNV.Items.Add("Nam");
                cboGioiTinhNV.Items.Add("Nữ");
                cboGioiTinhNV.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải giới tính: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadTinhTrangLamViec()
        {
            try
            {
                cboTKTinhTrangLV.Items.Clear();
                cboTKTinhTrangLV.Items.Add("Đang làm việc");
                cboTKTinhTrangLV.Items.Add("Đã nghỉ làm");
                cboTKTinhTrangLV.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tình trạng làm việc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadChucVuNV()
        {
            try
            {
                cboTKChucVu.Items.Clear();
                cboChucVu.Items.Clear();
                cboTKChucVu.Items.Add("Quản trị viên");
                cboTKChucVu.Items.Add("Quản lý cửa hàng");
                cboTKChucVu.Items.Add("Nhân viên thu ngân");
                cboChucVu.Items.Add("Quản trị viên");
                cboChucVu.Items.Add("Quản lý cửa hàng");
                cboChucVu.Items.Add("Nhân viên thu ngân");
                cboTKChucVu.SelectedIndex = -1; 
                cboChucVu.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chức vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadGoiYTenNV()
        {
            try
            {
                string query = "SELECT Ho_NV + ' ' + Ten_NV AS HoTen FROM NhanVien";
                DataTable dt = kn.LayDuLieu(query);

                AutoCompleteStringCollection goiY = new AutoCompleteStringCollection();
                foreach (DataRow row in dt.Rows)
                {
                    goiY.Add(row["HoTen"].ToString());
                }

                txtTKTenNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKTenNV.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKTenNV.AutoCompleteCustomSource = goiY;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải gợi ý Tên NV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadGoiYMaNV()
        {
            try
            {
                string query = "SELECT Ma_NV FROM NhanVien";
                DataTable dt = kn.LayDuLieu(query);

                AutoCompleteStringCollection goiY = new AutoCompleteStringCollection();
                foreach (DataRow row in dt.Rows)
                {
                    goiY.Add(row["Ma_NV"].ToString());
                }

                txtTKMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKMaNV.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKMaNV.AutoCompleteCustomSource = goiY;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải gợi ý Mã NV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadDanhSachNhanVien()
        {
            try
            {
                string query = @"
SELECT 
    Ma_NV AS [Mã nhân viên],
    Ho_NV + ' ' + Ten_NV AS [Họ tên],
    CASE WHEN GioiTinh = 1 THEN N'Nữ' ELSE N'Nam' END AS [Giới tính],
    CCCD AS [CCCD],
    DiaChi AS [Địa chỉ],
    CONVERT(varchar(10), NgaySinh, 103) AS [Ngày sinh],
    Sdt_Nv AS [SĐT],
    Chucvu_Nv AS [Chức vụ],
    CASE WHEN TinhTrang = 1 THEN N'Đang làm việc' 
         ELSE N'Đã nghỉ làm' END AS [Tình trạng làm việc]
FROM NhanVien
";

                DataTable dt = kn.LayDuLieu(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvDSNV.CellClick -= dgvDSNV_CellClick;
                    dgvDSNV.DataSource = dt;
                    dgvDSNV.CellClick += dgvDSNV_CellClick;

                    dgvDSNV.DataSource = dt;

                    dgvDSNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    dgvDSNV.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

                    dgvDSNV.Columns["Mã nhân viên"].Width = 110;
                    dgvDSNV.Columns["Họ tên"].Width = 165;
                    dgvDSNV.Columns["Giới tính"].Width = 70;
                    dgvDSNV.Columns["CCCD"].Width = 100;

                    dgvDSNV.Columns["Địa chỉ"].Width = 402;

                    dgvDSNV.Columns["Ngày sinh"].Width = 95;
                    dgvDSNV.Columns["SĐT"].Width = 100;
                    dgvDSNV.Columns["Chức vụ"].Width = 130;
                    dgvDSNV.Columns["Tình trạng làm việc"].Width = 150;

                    dgvDSNV.ColumnHeadersDefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    dgvDSNV.ColumnHeadersDefaultCellStyle.Font =
                        new Font("Times New Roman", 11, FontStyle.Bold);

                    dgvDSNV.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                    dgvDSNV.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                    dgvDSNV.EnableHeadersVisualStyles = false;

                    dgvDSNV.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;

                    dgvDSNV.DefaultCellStyle.Font =
                        new Font("Times New Roman", 11, FontStyle.Regular);

                    dgvDSNV.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                    dgvDSNV.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                    dgvDSNV.DefaultCellStyle.SelectionForeColor = Color.Black;

                    dgvDSNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDSNV.MultiSelect = false;
                    dgvDSNV.ReadOnly = true;
                    dgvDSNV.AllowUserToAddRows = false;
                    dgvDSNV.AllowUserToResizeRows = false;
                    dgvDSNV.RowHeadersVisible = false;

                    foreach (DataGridViewRow row in dgvDSNV.Rows)
                    {
                        if (row.Cells["Tình trạng làm việc"].Value?.ToString() == "Đã nghỉ làm")
                        {
                            row.DefaultCellStyle.BackColor = Color.DimGray;
                        }
                    }
                }
                else
                {
                    dgvDSNV.DataSource = null;
                    MessageBox.Show("Không có dữ liệu nhân viên để hiển thị!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void dgvDSNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void cboChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            SinhMaNVTuDong();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true; // bật chế độ thêm

            // Sau khi bật isAdding = true, nếu đã chọn sẵn chức vụ thì gọi luôn sinh mã
            if (cboChucVu.SelectedIndex != -1)
            {
                SinhMaNVTuDong();
            }
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text) ||
                    string.IsNullOrWhiteSpace(txtTenNV.Text) ||
                    cboGioiTinhNV.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtCCCD.Text) ||
                    string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                    string.IsNullOrWhiteSpace(txtSDT.Text) ||
                    cboChucVu.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string hoTen = txtTenNV.Text.Trim();
                string[] parts = hoTen.Split(' ');
                string tenNV = parts.Last(); 
                string hoNV = string.Join(" ", parts.Take(parts.Length - 1)); 

                string maNV = txtMaNV.Text.Trim();
                int gioiTinh = cboGioiTinhNV.SelectedItem.ToString() == "Nữ" ? 1 : 0;
                string cccd = txtCCCD.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string sdt = txtSDT.Text.Trim();
                DateTime ngaySinh = dtpNgaySinhNV.Value;
                string chucVu = cboChucVu.SelectedItem.ToString();
                int tinhTrang = chkDangLamViec.Checked ? 1 : 0;

                string checkQuery = "SELECT COUNT(*) FROM NhanVien WHERE Ma_NV = @MaNV";
                var checkParams = new Dictionary<string, object> { { "@MaNV", maNV } };
                SqlParameter[] sqlParams = checkParams
                    .Select(p => new SqlParameter(p.Key, p.Value ?? DBNull.Value))
                    .ToArray();

                DataTable dtCheck = kn.LayDuLieu(checkQuery, sqlParams);
                if (Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Mã nhân viên này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string insertQuery = @"
            INSERT INTO NhanVien (Ma_NV, Ho_NV, Ten_NV, GioiTinh, CCCD, DiaChi, NgaySinh, Sdt_Nv, Chucvu_Nv, TinhTrang)
            VALUES (@MaNV, @HoNV, @TenNV, @GioiTinh, @CCCD, @DiaChi, @NgaySinh, @Sdt, @ChucVu, @TinhTrang)";
                var parameters = new Dictionary<string, object>
        {
            { "@MaNV", maNV },
            { "@HoNV", hoNV },
            { "@TenNV", tenNV },
            { "@GioiTinh", gioiTinh },
            { "@CCCD", cccd },
            { "@DiaChi", diaChi },
            { "@NgaySinh", ngaySinh },
            { "@Sdt", sdt },
            { "@ChucVu", chucVu },
            { "@TinhTrang", tinhTrang }
        };

                int kq = kn.ThucThi(insertQuery, parameters);
                if (kq > 0)
                {
                    MessageBox.Show("Thêm nhân viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã thêm nhân viên mới: {txtMaNV.Text} - {txtTenNV.Text}");
                    LoadDanhSachNhanVien();
                    ResetForm();
                    isAdding = false;
                }
                else
                {
                    MessageBox.Show("Không thể thêm nhân viên mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có chọn nhân viên chưa
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNV = txtMaNV.Text.Trim();

                // Kiểm tra nhân viên có tồn tại trong DB
                string queryCheck = "SELECT * FROM NhanVien WHERE RTRIM(LTRIM(Ma_NV)) = @MaNV";
                SqlParameter[] paramCheck = { new SqlParameter("@MaNV", maNV) };
                DataTable dt = kn.LayDuLieu(queryCheck, paramCheck);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên trong cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow old = dt.Rows[0];

                // Lấy dữ liệu mới từ form
                string hoTen = txtTenNV.Text.Trim();
                string[] parts = hoTen.Split(' ');
                string tenNV = parts.Last();
                string hoNV = string.Join(" ", parts.Take(parts.Length - 1));
                int gioiTinh = cboGioiTinhNV.SelectedItem?.ToString() == "Nữ" ? 1 : 0;
                string cccd = txtCCCD.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string sdt = txtSDT.Text.Trim();
                DateTime ngaySinh = dtpNgaySinhNV.Value;
                string chucVu = cboChucVu.SelectedItem?.ToString();
                int tinhTrang = chkDangLamViec.Checked ? 1 : 0;

                // Kiểm tra có thay đổi gì không
                bool daThayDoi =
                    old["Ho_NV"].ToString().Trim() != hoNV ||
                    old["Ten_NV"].ToString().Trim() != tenNV ||
                    Convert.ToInt32(old["GioiTinh"]) != gioiTinh ||
                    old["CCCD"].ToString().Trim() != cccd ||
                    old["DiaChi"].ToString().Trim() != diaChi ||
                    Convert.ToDateTime(old["NgaySinh"]).Date != ngaySinh.Date ||
                    old["Sdt_Nv"].ToString().Trim() != sdt ||
                    old["Chucvu_Nv"].ToString().Trim() != chucVu ||
                    Convert.ToInt32(old["TinhTrang"]) != tinhTrang;

                if (!daThayDoi)
                {
                    MessageBox.Show("Vui lòng chỉnh sửa ít nhất một thông tin trước khi lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Xác nhận cập nhật
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc muốn cập nhật thông tin của nhân viên {maNV} - {hoTen} không?",
                    "Xác nhận sửa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                    return;

                // Update dữ liệu
                string updateQuery = @"
UPDATE NhanVien
SET Ho_NV = @HoNV,
    Ten_NV = @TenNV,
    GioiTinh = @GioiTinh,
    CCCD = @CCCD,
    DiaChi = @DiaChi,
    NgaySinh = @NgaySinh,
    Sdt_Nv = @SDT,
    Chucvu_Nv = @ChucVu,
    TinhTrang = @TinhTrang
WHERE RTRIM(LTRIM(Ma_NV)) = @MaNV";

                var parameters = new Dictionary<string, object>
        {
            { "@MaNV", maNV },
            { "@HoNV", hoNV },
            { "@TenNV", tenNV },
            { "@GioiTinh", gioiTinh },
            { "@CCCD", cccd },
            { "@DiaChi", diaChi },
            { "@NgaySinh", ngaySinh },
            { "@SDT", sdt },
            { "@ChucVu", chucVu },
            { "@TinhTrang", tinhTrang }
        };

                int result = kn.ThucThi(updateQuery, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã sửa thông tin nhân viên {maNV} - {txtTenNV.Text}");
                    LoadDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật thông tin nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResetForm()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtCCCD.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();

            cboGioiTinhNV.SelectedIndex = -1;
            cboChucVu.SelectedIndex = -1;

            dtpNgaySinhNV.Value = DateTime.Today;

            chkDangLamViec.Checked = true;

            dgvDSNV.ClearSelection();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNV = txtMaNV.Text.Trim();
                string tenNV = txtTenNV.Text.Trim();

                string queryCheckHD = "SELECT COUNT(*) FROM HoaDon WHERE Ma_NV = @MaNV";
                SqlParameter[] paramCheck = { new SqlParameter("@MaNV", maNV) };
                DataTable dtCheck = kn.LayDuLieu(queryCheckHD, paramCheck);

                int soHoaDon = Convert.ToInt32(dtCheck.Rows[0][0]);

                if (soHoaDon > 0)
                {
                    DialogResult confirm = MessageBox.Show(
                        $"Nhân viên {maNV} - {tenNV} đã lập {soHoaDon} hóa đơn.\nKhông thể xóa nhân viên này!\n\nBạn có muốn cập nhật thành 'Đã nghỉ làm' không?",
                        "Xác nhận cập nhật trạng thái",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        string updateQuery = "UPDATE NhanVien SET TinhTrang = 0 WHERE Ma_NV = @MaNV";
                        var parameters = new Dictionary<string, object> { { "@MaNV", maNV } };
                        int kq = kn.ThucThi(updateQuery, parameters);

                        if (kq > 0)
                        {
                            MessageBox.Show($"Đã cập nhật nhân viên {maNV} thành 'Đã nghỉ làm'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã cập nhật nhân viên {maNV} thành 'Đã nghỉ làm'.");
                            LoadDanhSachNhanVien();
                        }
                        else
                        {
                            MessageBox.Show("Không thể cập nhật trạng thái nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    return; 
                }

                DialogResult confirmDelete = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa nhân viên {maNV} - {tenNV} không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmDelete == DialogResult.No)
                {
                    return;
                }

                string deleteQuery = "DELETE FROM NhanVien WHERE Ma_NV = @MaNV";
                var paramDel = new Dictionary<string, object> { { "@MaNV", maNV } };
                int result = kn.ThucThi(deleteQuery, paramDel);

                if (result > 0)
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' đã xóa nhân viên {maNV} - {tenNV}.");
                    LoadDanhSachNhanVien();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Không thể xóa nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                ResetForm();
                LoadDanhSachNhanVien();
                LoadGoiYMaNV();
                LoadGoiYTenNV();
                LoadChucVuNV();
                LoadTinhTrangLamViec();
                LoadGioiTinhNV();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimNCC_Click_1(object sender, EventArgs e)
        {
            try
            {
                string maNV = txtTKMaNV.Text.Trim();
                string tenNV = txtTKTenNV.Text.Trim();
                string chucVu = cboTKChucVu.SelectedIndex != -1 ? cboTKChucVu.SelectedItem.ToString() : "";
                string tinhTrang = cboTKTinhTrangLV.SelectedIndex != -1 ? cboTKTinhTrangLV.SelectedItem.ToString() : "";

                if (string.IsNullOrEmpty(maNV) && string.IsNullOrEmpty(tenNV) &&
                    string.IsNullOrEmpty(chucVu) && string.IsNullOrEmpty(tinhTrang))
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                StringBuilder queryBuilder = new StringBuilder(@"
        SELECT 
            Ma_NV AS [Mã nhân viên],
            Ho_NV + ' ' + Ten_NV AS [Họ tên],
            CASE WHEN GioiTinh = 1 THEN N'Nữ' ELSE N'Nam' END AS [Giới tính],
            CCCD AS [CCCD],
            DiaChi AS [Địa chỉ],
            CONVERT(varchar(10), NgaySinh, 103) AS [Ngày sinh],
            Sdt_Nv AS [SĐT],
            Chucvu_Nv AS [Chức vụ],
            CASE WHEN TinhTrang = 1 THEN N'Đang làm việc' ELSE N'Đã nghỉ làm' END AS [Tình trạng làm việc]
        FROM NhanVien
        WHERE 1=1
        ");

                if (!string.IsNullOrEmpty(maNV))
                    queryBuilder.Append($" AND Ma_NV LIKE N'%{maNV}%'");

                if (!string.IsNullOrEmpty(tenNV))
                    queryBuilder.Append($" AND (Ho_NV + ' ' + Ten_NV) LIKE N'%{tenNV}%'");

                if (!string.IsNullOrEmpty(chucVu))
                    queryBuilder.Append($" AND Chucvu_Nv = N'{chucVu}'");

                if (!string.IsNullOrEmpty(tinhTrang))
                {
                    if (tinhTrang == "Đang làm việc")
                        queryBuilder.Append(" AND TinhTrang = 1");
                    else if (tinhTrang == "Đã nghỉ làm")
                        queryBuilder.Append(" AND TinhTrang = 0");
                }

                DataTable dt = kn.LayDuLieu(queryBuilder.ToString());

                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvDSNV.DataSource = dt;

                    dgvDSNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    dgvDSNV.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

                    dgvDSNV.Columns["Mã nhân viên"].Width = 110;
                    dgvDSNV.Columns["Họ tên"].Width = 170;
                    dgvDSNV.Columns["Giới tính"].Width = 70;
                    dgvDSNV.Columns["CCCD"].Width = 100;

                    dgvDSNV.Columns["Địa chỉ"].Width = 397;

                    dgvDSNV.Columns["Ngày sinh"].Width = 95;
                    dgvDSNV.Columns["SĐT"].Width = 100;
                    dgvDSNV.Columns["Chức vụ"].Width = 130;
                    dgvDSNV.Columns["Tình trạng làm việc"].Width = 150;

                    dgvDSNV.ColumnHeadersDefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    dgvDSNV.ColumnHeadersDefaultCellStyle.Font =
                        new Font("Times New Roman", 11, FontStyle.Bold);

                    dgvDSNV.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                    dgvDSNV.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                    dgvDSNV.EnableHeadersVisualStyles = false;

                    dgvDSNV.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;

                    dgvDSNV.DefaultCellStyle.Font =
                        new Font("Times New Roman", 11, FontStyle.Regular);

                    dgvDSNV.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                    dgvDSNV.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                    dgvDSNV.DefaultCellStyle.SelectionForeColor = Color.Black;

                    dgvDSNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDSNV.MultiSelect = false;
                    dgvDSNV.ReadOnly = true;
                    dgvDSNV.AllowUserToAddRows = false;
                    dgvDSNV.AllowUserToResizeRows = false;
                    dgvDSNV.RowHeadersVisible = false;

                    foreach (DataGridViewRow row in dgvDSNV.Rows)
                    {
                        if (row.Cells["Tình trạng làm việc"].Value?.ToString() == "Đã nghỉ làm")
                        {
                            row.DefaultCellStyle.BackColor = Color.DimGray;
                        }
                    }
                }
                else
                {
                    dgvDSNV.DataSource = null;
                    MessageBox.Show("Không tìm thấy nhân viên phù hợp!",
                        "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm nhân viên: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool isAdding = false;
        private void SinhMaNVTuDong()
        {
            try
            {
                if (cboChucVu.SelectedIndex == -1)
                {
                    txtMaNV.Clear();
                    return;
                }

                string prefix = "";
                switch (cboChucVu.SelectedItem.ToString())
                {
                    case "Quản trị viên":
                        prefix = "QT";
                        break;
                    case "Quản lý cửa hàng":
                        prefix = "QL";
                        break;
                    case "Nhân viên thu ngân":
                        prefix = "TN";
                        break;
                }

                if (string.IsNullOrEmpty(prefix))
                {
                    txtMaNV.Clear();
                    return;
                }

                string query = $"SELECT TOP 1 Ma_NV FROM NhanVien WHERE Ma_NV LIKE '{prefix}%' ORDER BY Ma_NV DESC";
                DataTable dt = kn.LayDuLieu(query);

                int soTiepTheo = 1;
                if (dt.Rows.Count > 0)
                {
                    string maHienTai = dt.Rows[0]["Ma_NV"].ToString();
                    string soCuoi = maHienTai.Substring(2);
                    if (int.TryParse(soCuoi, out int so))
                    {
                        soTiepTheo = so + 1;
                    }
                }

                txtMaNV.Text = $"{prefix}{soTiepTheo:D2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo mã nhân viên tự động: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvDSNV_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            isAdding = false;
            if (dgvDSNV.CurrentRow != null)
            {
                DataGridViewRow row = dgvDSNV.CurrentRow;
                cboChucVu.SelectedIndexChanged -= cboChucVu_SelectedIndexChanged;

                txtMaNV.Text = row.Cells["Mã nhân viên"].Value?.ToString();
                txtTenNV.Text = row.Cells["Họ tên"].Value?.ToString();
                cboGioiTinhNV.SelectedItem = row.Cells["Giới tính"].Value?.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value?.ToString();
                txtDiaChi.Text = row.Cells["Địa chỉ"].Value?.ToString();
                txtSDT.Text = row.Cells["SĐT"].Value?.ToString();
                cboChucVu.SelectedItem = row.Cells["Chức vụ"].Value?.ToString();

                if (DateTime.TryParseExact(row.Cells["Ngày sinh"].Value?.ToString(), "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime ngaySinh))
                {
                    dtpNgaySinhNV.Value = ngaySinh;
                }

                chkDangLamViec.Checked = row.Cells["Tình trạng làm việc"].Value?.ToString() == "Đang làm việc";

                cboChucVu.SelectedIndexChanged += cboChucVu_SelectedIndexChanged;
            }
        }
    }
}
