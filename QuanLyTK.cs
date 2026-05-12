using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner
{
    public partial class QuanLyTK : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLyTK(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void QuanLyTK_Load(object sender, EventArgs e)
        {
            dgvDS.CurrentCellDirtyStateChanged += dgvDS_CurrentCellDirtyStateChanged;
            CapNhatSoLuongYeuCau();
            txtMK.UseSystemPasswordChar = true;
            cboQuyen.Items.Clear();
            cboQuyen.Items.Add("Quản trị viên");
            cboQuyen.Items.Add("Nhân viên thu ngân");
            cboQuyen.Items.Add("Quản lý cửa hàng");
            cboQuyen.SelectedIndex = -1; 
            LoadGoiYMaNV();
            CapNhatSoLuongYeuCau();
        }
        private void LoadGoiYMaNV()
        {
            try
            {
                string query = "SELECT Ma_NV FROM NhanVien"; 
                DataTable dt = kn.LayDuLieu(query);

                AutoCompleteStringCollection source = new AutoCompleteStringCollection();

                foreach (DataRow row in dt.Rows)
                {
                    source.Add(row["Ma_NV"].ToString());
                }

                txtMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtMaNV.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtMaNV.AutoCompleteCustomSource = source;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải gợi ý Mã nhân viên: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CapNhatSoLuongYeuCau()
        {
            string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
            int soYeuCauCapLaiMK = 0;
            int soYeuCauKhac = 0;

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('|');
                    if (parts.Length < 4)
                        continue;

                    string tinhTrang = parts[3].Trim();
                    if (!tinhTrang.Equals("Chưa xử lý", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string p2 = parts[1].Trim();
                    string p3 = parts[2].Trim();
                    if (Regex.IsMatch(p3, @"^\d{9,11}$"))
                    {
                        soYeuCauCapLaiMK++;
                    }
                    else
                    {
                        soYeuCauKhac++;
                    }
                }
            }

            btnXemYCCapLaiMK.Text = $"Xem yêu cầu cấp lại mật khẩu ({soYeuCauCapLaiMK})";
            btnXemYCHoTro.Text = $"Xem yêu cầu hỗ trợ ({soYeuCauKhac})";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void QuanLyTK_Activated(object sender, EventArgs e)
        {
            CapNhatSoLuongYeuCau();
        }
        private bool KiemTraMatKhauHopLe(string matKhau)
        {
            string pattern = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{6,}$";
            return Regex.IsMatch(matKhau, pattern);
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDN.Text.Trim();
                string matKhau = txtMK.Text.Trim();
                string quyen = cboQuyen.Text.Trim();
                string maNV = txtMaNV.Text.Trim();

                if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau) ||
                    string.IsNullOrWhiteSpace(quyen) || string.IsNullOrWhiteSpace(maNV))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin tài khoản!", "Thiếu dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkUser = "SELECT * FROM TaiKhoan WHERE TenDn = @TenDn";
                SqlParameter[] prmCheck = { new SqlParameter("@TenDn", tenDN) };
                DataTable dtCheck = kn.LayDuLieu(checkUser, prmCheck);
                if (dtCheck.Rows.Count > 0)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkNV = "SELECT * FROM TaiKhoan WHERE Ma_Nv = @MaNV";
                SqlParameter[] prmCheckNV = { new SqlParameter("@MaNV", maNV) };
                DataTable dtCheckNV = kn.LayDuLieu(checkNV, prmCheckNV);
                if (dtCheckNV.Rows.Count > 0)
                {
                    MessageBox.Show("Nhân viên này đã có tài khoản! Không thể tạo thêm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string queryNV = "SELECT Chucvu_Nv FROM NhanVien WHERE Ma_Nv = @MaNV";
                SqlParameter[] prmNV = { new SqlParameter("@MaNV", maNV) };
                DataTable dtNV = kn.LayDuLieu(queryNV, prmNV);
                if (dtNV.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên có mã này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string chucVu = dtNV.Rows[0]["Chucvu_Nv"].ToString().Trim();
                if (!string.Equals(chucVu, quyen, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Chức vụ của nhân viên là '{chucVu}', không khớp với quyền '{quyen}'!",
                        "Sai chức vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!KiemTraMatKhauHopLe(matKhau))
                {
                    MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự, bao gồm chữ cái, chữ số và ký tự đặc biệt!",
                        "Mật khẩu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string insertQuery = "INSERT INTO TaiKhoan (TenDn, MatKhau, Quyen_Tk, Ma_Nv) VALUES (@TenDn, @MatKhau, @Quyen, @MaNV)";
                var insertParams = new Dictionary<string, object>
        {
            { "@TenDn", tenDN },
            { "@MatKhau", matKhau },
            { "@Quyen", quyen },
            { "@MaNV", maNV }
        };

                kn.ThucThi(insertQuery, insertParams);

                LogHelper.WriteLog($"[{nguoiDangNhap}] đã thêm tài khoản mới: {tenDN} (Nhân viên: {maNV}, Quyền: {quyen})");

                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenDN.Clear();
                txtMK.Clear();
                txtMaNV.Clear();
                cboQuyen.SelectedIndex = -1;
                txtTenDN.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
    }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDN.Text.Trim();

                if (string.IsNullOrWhiteSpace(tenDN))
                {
                    MessageBox.Show("Vui lòng nhập hoặc chọn tên đăng nhập cần xóa!",
                        "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string logFile = @"C:\Users\ADMIN\Downloads\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\09_NguyenLeMinhThu_QuanLyBanHangChoDoanhNghiepBCorner\bin\Debug\NhatKyHoatDong.txt";


                bool coHoatDong = false;

                try
                {
                    if (File.Exists(logFile))
                    {
                        foreach (string line in File.ReadLines(logFile, Encoding.UTF8))
                        {
                            if (line.IndexOf($"[{tenDN}]", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                coHoatDong = true;
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đọc file nhật ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (coHoatDong)
                {
                    MessageBox.Show(
                        $"Không thể xóa tài khoản '{tenDN}' vì đã có hoạt động trong nhật ký hệ thống!",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản '{tenDN}' không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No) return;

                string deleteQuery = "DELETE FROM TaiKhoan WHERE TenDn = @TenDn";
                var prmXoa = new Dictionary<string, object> { { "@TenDn", tenDN } };
                kn.ThucThi(deleteQuery, prmXoa);

                LogHelper.WriteLog($"[{nguoiDangNhap}] đã xóa tài khoản: {tenDN}");

                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenDN.Clear();
                txtMK.Clear();
                txtMaNV.Clear();
                cboQuyen.SelectedIndex = -1;
                txtTenDN.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
    }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDN.Text.Trim();
                string matKhau = txtMK.Text.Trim();
                string quyen = cboQuyen.Text.Trim();
                string maNV = txtMaNV.Text.Trim();

                if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau) ||
                    string.IsNullOrWhiteSpace(quyen) || string.IsNullOrWhiteSpace(maNV))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin tài khoản cần sửa!", "Thiếu dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkUser = "SELECT * FROM TaiKhoan WHERE TenDn = @TenDn";
                SqlParameter[] prmCheck = { new SqlParameter("@TenDn", tenDN) };
                DataTable dtTK = kn.LayDuLieu(checkUser, prmCheck);

                if (dtTK.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string oldMatKhau = dtTK.Rows[0]["MatKhau"].ToString().Trim();
                string oldQuyen = dtTK.Rows[0]["Quyen_Tk"].ToString().Trim();
                string oldMaNV = dtTK.Rows[0]["Ma_Nv"].ToString().Trim();

                if (oldMatKhau == matKhau && oldQuyen == quyen && oldMaNV == maNV)
                {
                    MessageBox.Show("Chưa có thay đổi nào để cập nhật!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Lấy chức vụ của nhân viên
                string queryNV = "SELECT Chucvu_Nv FROM NhanVien WHERE Ma_Nv = @MaNV";
                SqlParameter[] prmNV = { new SqlParameter("@MaNV", maNV) };
                DataTable dtNV = kn.LayDuLieu(queryNV, prmNV);

                if (dtNV.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên có mã này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string chucVu = dtNV.Rows[0]["Chucvu_Nv"].ToString().Trim();

                // KIỂM TRA QUYỀN KHỚP CHỨC VỤ
                if (!string.Equals(chucVu, quyen, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Chức vụ của nhân viên là '{chucVu}', không khớp với quyền '{quyen}'!\nVui lòng chọn quyền đúng.",
                        "Sai chức vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Dừng không thực hiện cập nhật gì
                }

                // Kiểm tra mật khẩu hợp lệ
                if (!KiemTraMatKhauHopLe(matKhau))
                {
                    MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự, bao gồm chữ cái, chữ số và ký tự đặc biệt!",
                        "Mật khẩu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc muốn sửa tài khoản '{tenDN}' không?",
                    "Xác nhận sửa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                    return;

                // Thực hiện cập nhật chỉ bảng TaiKhoan
                string updateQuery = "UPDATE TaiKhoan SET MatKhau = @MatKhau, Quyen_Tk = @Quyen WHERE TenDn = @TenDn";
                var updateParams = new Dictionary<string, object>
        {
            { "@TenDn", tenDN },
            { "@MatKhau", matKhau },
            { "@Quyen", quyen }
        };
                kn.ThucThi(updateQuery, updateParams);

                LogHelper.WriteLog($"[{nguoiDangNhap}] đã sửa tài khoản '{tenDN}' (Nhân viên: {maNV}, Quyền: {quyen})");

                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTenDN.Clear();
                txtMK.Clear();
                txtMaNV.Clear();
                cboQuyen.SelectedIndex = -1;
                txtTenDN.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDN = txtTenDN.Text.Trim();
                string quyen = cboQuyen.Text.Trim();
                string maNV = txtMaNV.Text.Trim();

                if (string.IsNullOrEmpty(tenDN) && string.IsNullOrEmpty(quyen) && string.IsNullOrEmpty(maNV))
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm (Tên đăng nhập, Quyền hoặc Mã nhân viên).",
                        "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string query = "SELECT Ma_Nv AS [Mã nhân viên], TenDn AS [Tên đăng nhập], MatKhau AS [Mật khẩu], Quyen_Tk AS [Quyền] FROM TaiKhoan WHERE 1=1";
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrEmpty(tenDN))
                {
                    query += " AND TenDn LIKE @TenDn";
                    parameters.Add(new SqlParameter("@TenDn", "%" + tenDN + "%"));
                }

                if (!string.IsNullOrEmpty(quyen))
                {
                    query += " AND Quyen_Tk = @Quyen";
                    parameters.Add(new SqlParameter("@Quyen", quyen));
                }

                if (!string.IsNullOrEmpty(maNV))
                {
                    query += " AND Ma_Nv LIKE @MaNV";
                    parameters.Add(new SqlParameter("@MaNV", "%" + maNV + "%"));
                }

                DataTable dt = kn.LayDuLieu(query, parameters.ToArray());

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản nào phù hợp!", "Kết quả trống",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvDS.DataSource = null;
                    return;
                }

                dgvDS.DataSource = dt;

                foreach (DataGridViewRow row in dgvDS.Rows)
                {
                    if (row.Cells["Mật khẩu"].Value != null)
                    {
                        string pw = row.Cells["Mật khẩu"].Value.ToString();
                        row.Cells["Mật khẩu"].Value = new string('●', pw.Length); // dùng ký tự chấm tròn
                    }
                }

                dgvDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDS.MultiSelect = false;
                dgvDS.ReadOnly = true;
                dgvDS.AllowUserToAddRows = false;
                dgvDS.AllowUserToResizeRows = false;
                dgvDS.RowHeadersVisible = false;

                dgvDS.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDS.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDS.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDS.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                dgvDS.EnableHeadersVisualStyles = false;

                dgvDS.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDS.DefaultCellStyle.ForeColor = Color.Black;
                dgvDS.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                LogHelper.WriteLog($"[{nguoiDangNhap}] đã tìm kiếm tài khoản theo tiêu chí: TenDN='{tenDN}', Quyen='{quyen}', MaNV='{maNV}'");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
    }

        private void dgvDS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || dgvDS.CurrentRow == null)
                    return;

                if (!dgvDS.Columns.Contains("Mã nhân viên"))
                    return;

                DataGridViewRow row = dgvDS.CurrentRow;

                txtMaNV.Text = row.Cells["Mã nhân viên"].Value?.ToString();
                txtTenDN.Text = row.Cells["Tên đăng nhập"].Value?.ToString();

                string tenDN = txtTenDN.Text.Trim();
                if (!string.IsNullOrEmpty(tenDN))
                {
                    string query = "SELECT MatKhau FROM TaiKhoan WHERE TenDn = @TenDn";
                    SqlParameter[] prm = { new SqlParameter("@TenDn", tenDN) };
                    DataTable dt = kn.LayDuLieu(query, prm);
                    if (dt.Rows.Count > 0)
                        txtMK.Text = dt.Rows[0]["MatKhau"].ToString();
                }

                cboQuyen.Text = row.Cells["Quyền"].Value?.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin tài khoản: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnXemYCCapLaiMK_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Không tìm thấy file yêu cầu hỗ trợ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataTable dt = new DataTable();
                dt.Columns.Add("Người gửi");
                dt.Columns.Add("Mã NV");
                dt.Columns.Add("Số điện thoại");
                dt.Columns.Add("Tình trạng");
                dt.Columns.Add("Đã xử lý", typeof(bool));
                dt.Columns.Add("Dòng gốc"); 
                dt.Columns.Add("Chỉ số", typeof(int));

                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 4) continue;

                    string nguoiGui = parts[0].Trim();
                    string maNV = parts[1].Trim();
                    string soDT = parts[2].Trim();
                    string tinhTrang = parts[3].Trim();

                    string lowerAll = (nguoiGui + " " + maNV + " " + soDT).ToLower();
                    if (lowerAll.Contains("quên mật khẩu") || lowerAll.Contains("cấp lại mật khẩu"))
                    {
                        bool daXuLy = !tinhTrang.Equals("Chưa xử lý", StringComparison.OrdinalIgnoreCase);
                        dt.Rows.Add(nguoiGui, maNV, soDT, tinhTrang, daXuLy, line, i);
                    }
                }

                dgvDS.DataSource = dt;

                dgvDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDS.MultiSelect = false;
                dgvDS.AllowUserToAddRows = false;
                dgvDS.AllowUserToResizeRows = false;
                dgvDS.RowHeadersVisible = false;

                dgvDS.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDS.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDS.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDS.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                dgvDS.EnableHeadersVisualStyles = false;

                dgvDS.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDS.DefaultCellStyle.ForeColor = Color.Black;
                dgvDS.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDS.Columns["Người gửi"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvDS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvDS.Columns["Dòng gốc"].Visible = false;
                dgvDS.Columns["Chỉ số"].Visible = false;
                if (dgvDS.Columns.Contains("Người gửi"))
                    dgvDS.Columns["Người gửi"].FillWeight = 160;
                if (dgvDS.Columns.Contains("Đã xử lý"))
                    dgvDS.Columns["Đã xử lý"].FillWeight = 120;
                if (dgvDS.Columns.Contains("Mã NV"))
                    dgvDS.Columns["Mã NV"].FillWeight = 100;
                if (dgvDS.Columns.Contains("Số điện thoại"))
                    dgvDS.Columns["Số điện thoại"].FillWeight = 160;
                dgvDS.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDS.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDS.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc yêu cầu cấp lại mật khẩu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public void LoadDanhSachYeuCauCapLaiMK()
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Không tìm thấy file yêu cầu hỗ trợ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataTable dt = new DataTable();
                dt.Columns.Add("Người gửi");
                dt.Columns.Add("Mã NV");
                dt.Columns.Add("Số điện thoại");
                dt.Columns.Add("Tình trạng");
                dt.Columns.Add("Đã xử lý", typeof(bool));
                dt.Columns.Add("Dòng gốc");
                dt.Columns.Add("Chỉ số", typeof(int));

                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 4) continue;

                    string nguoiGui = parts[0].Trim();
                    string maNV = parts[1].Trim();
                    string soDT = parts[2].Trim();
                    string tinhTrang = parts[3].Trim();

                    string lowerAll = (nguoiGui + " " + maNV + " " + soDT).ToLower();
                    if (lowerAll.Contains("quên mật khẩu") || lowerAll.Contains("cấp lại mật khẩu"))
                    {
                        bool daXuLy = !tinhTrang.Equals("Chưa xử lý", StringComparison.OrdinalIgnoreCase);
                        dt.Rows.Add(nguoiGui, maNV, soDT, tinhTrang, daXuLy, line, i);
                    }
                }

                dgvDS.DataSource = dt;

                // Các thiết lập DataGridView
                dgvDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDS.MultiSelect = false;
                dgvDS.AllowUserToAddRows = false;
                dgvDS.AllowUserToResizeRows = false;
                dgvDS.RowHeadersVisible = false;

                dgvDS.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDS.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDS.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDS.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                dgvDS.EnableHeadersVisualStyles = false;

                dgvDS.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDS.DefaultCellStyle.ForeColor = Color.Black;
                dgvDS.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDS.Columns["Người gửi"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvDS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvDS.Columns["Dòng gốc"].Visible = false;
                dgvDS.Columns["Chỉ số"].Visible = false;
                if (dgvDS.Columns.Contains("Người gửi"))
                    dgvDS.Columns["Người gửi"].FillWeight = 160;
                if (dgvDS.Columns.Contains("Đã xử lý"))
                    dgvDS.Columns["Đã xử lý"].FillWeight = 120;
                if (dgvDS.Columns.Contains("Mã NV"))
                    dgvDS.Columns["Mã NV"].FillWeight = 100;
                if (dgvDS.Columns.Contains("Số điện thoại"))
                    dgvDS.Columns["Số điện thoại"].FillWeight = 160;
                dgvDS.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDS.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDS.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc yêu cầu cấp lại mật khẩu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDS.Columns[e.ColumnIndex].Name == "Đã xử lý")
            {
                dgvDS.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnXemYCHoTro_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Không tìm thấy file yêu cầu hỗ trợ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataTable dt = new DataTable();
                dt.Columns.Add("Người gửi");
                dt.Columns.Add("Vấn đề");
                dt.Columns.Add("Thời gian");
                dt.Columns.Add("Tình trạng");
                dt.Columns.Add("Đã xử lý", typeof(bool));
                dt.Columns.Add("Dòng gốc");
                dt.Columns.Add("Chỉ số", typeof(int));

                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 4) continue;

                    string nguoiGui = parts[0].Trim();
                    string vanDe = parts[1].Trim();

                    string thoiGianStr = parts[2].Trim();
                    string thoiGianFormatted = thoiGianStr;

                    if (DateTime.TryParse(thoiGianStr, out DateTime tg))
                    {
                        thoiGianFormatted = tg.ToString("dd/MM/yyyy HH:mm:ss");
                    }

                    string tinhTrang = parts[3].Trim();


                    string lowerAll = (nguoiGui + " " + vanDe).ToLower();
                    if (lowerAll.Contains("quên mật khẩu") || lowerAll.Contains("cấp lại mật khẩu"))
                        continue;

                    bool daXuLy = !tinhTrang.Equals("Chưa xử lý", StringComparison.OrdinalIgnoreCase);
                    dt.Rows.Add(nguoiGui, vanDe, thoiGianFormatted, tinhTrang, daXuLy, line, i);
                }

                dgvDS.DataSource = dt;
                dgvDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDS.MultiSelect = false;
                dgvDS.AllowUserToAddRows = false;
                dgvDS.AllowUserToResizeRows = false;
                dgvDS.RowHeadersVisible = false;
                dgvDS.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDS.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDS.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDS.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                dgvDS.EnableHeadersVisualStyles = false;
                dgvDS.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDS.DefaultCellStyle.ForeColor = Color.Black;
                dgvDS.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDS.Columns["Vấn đề"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvDS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvDS.Columns["Dòng gốc"].Visible = false;
                dgvDS.Columns["Chỉ số"].Visible = false;
                if (dgvDS.Columns.Contains("Người gửi"))
                    dgvDS.Columns["Người gửi"].FillWeight = 100;
                if (dgvDS.Columns.Contains("Vấn đề"))
                    dgvDS.Columns["Vấn đề"].FillWeight = 480;
                dgvDS.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDS.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDS.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc yêu cầu hỗ trợ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadDanhSachYeuCauHoTro()
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Không tìm thấy file yêu cầu hỗ trợ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataTable dt = new DataTable();
                dt.Columns.Add("Người gửi");
                dt.Columns.Add("Vấn đề");
                dt.Columns.Add("Thời gian");
                dt.Columns.Add("Tình trạng");
                dt.Columns.Add("Đã xử lý", typeof(bool));
                dt.Columns.Add("Dòng gốc");
                dt.Columns.Add("Chỉ số", typeof(int));

                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length < 4) continue;

                    string nguoiGui = parts[0].Trim();
                    string vanDe = parts[1].Trim();

                    string thoiGianStr = parts[2].Trim();
                    string thoiGianFormatted = thoiGianStr;

                    if (DateTime.TryParse(thoiGianStr, out DateTime tg))
                    {
                        thoiGianFormatted = tg.ToString("dd/MM/yyyy HH:mm:ss");
                    }

                    string tinhTrang = parts[3].Trim();

                    string lowerAll = (nguoiGui + " " + vanDe).ToLower();
                    if (lowerAll.Contains("quên mật khẩu") || lowerAll.Contains("cấp lại mật khẩu"))
                        continue;

                    bool daXuLy = !tinhTrang.Equals("Chưa xử lý", StringComparison.OrdinalIgnoreCase);
                    dt.Rows.Add(nguoiGui, vanDe, thoiGianFormatted, tinhTrang, daXuLy, line, i);
                }

                dgvDS.DataSource = dt;

                // Thiết lập DataGridView
                dgvDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDS.MultiSelect = false;
                dgvDS.AllowUserToAddRows = false;
                dgvDS.AllowUserToResizeRows = false;
                dgvDS.RowHeadersVisible = false;

                dgvDS.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDS.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDS.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvDS.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
                dgvDS.EnableHeadersVisualStyles = false;

                dgvDS.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDS.DefaultCellStyle.ForeColor = Color.Black;
                dgvDS.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDS.Columns["Vấn đề"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvDS.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvDS.Columns["Dòng gốc"].Visible = false;
                dgvDS.Columns["Chỉ số"].Visible = false;

                if (dgvDS.Columns.Contains("Người gửi"))
                    dgvDS.Columns["Người gửi"].FillWeight = 100;
                if (dgvDS.Columns.Contains("Vấn đề"))
                    dgvDS.Columns["Vấn đề"].FillWeight = 480;

                dgvDS.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDS.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDS.DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc yêu cầu hỗ trợ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDS_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDS.IsCurrentCellDirty)
            {
                dgvDS.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvDS_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDS.Columns[e.ColumnIndex].Name == "Đã xử lý")
            {
                try
                {
                    string filePath = Path.Combine(Application.StartupPath, "YeuCauHoTro.txt");
                    if (!File.Exists(filePath))
                    {
                        MessageBox.Show("Không tìm thấy file YeuCauHoTro.txt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DataGridViewRow row = dgvDS.Rows[e.RowIndex];
                    bool daXuLy = Convert.ToBoolean(row.Cells["Đã xử lý"].Value);
                    int chiSo = Convert.ToInt32(row.Cells["Chỉ số"].Value); 

                    var lines = File.ReadAllLines(filePath, Encoding.UTF8);

                    if (chiSo >= 0 && chiSo < lines.Length)
                    {
                        string[] parts = lines[chiSo].Split('|');
                        if (parts.Length >= 4)
                        {
                            parts[3] = daXuLy ? "Đã xử lý" : "Chưa xử lý";
                            lines[chiSo] = string.Join("|", parts);
                            File.WriteAllLines(filePath, lines, Encoding.UTF8);
                        }

                        CapNhatSoLuongYeuCau();
                        string nguoiGui = row.Cells["Người gửi"].Value.ToString();
                        string vanDe = dgvDS.Columns.Contains("Vấn đề")
                            ? row.Cells["Vấn đề"].Value.ToString()
                            : "Yêu cầu cấp lại mật khẩu"; 
                        string action = daXuLy ? "Xử lý" : "Bỏ xử lý";
                        LogHelper.WriteLog($"Người dùng '{nguoiDangNhap}' {action} yêu cầu của '{nguoiGui}' - '{vanDe}'");

                        MessageBox.Show("Cập nhật trạng thái thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật trạng thái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDS.DataSource = null;
                txtTenDN.Clear();
                txtMK.Clear();
                txtMaNV.Clear();
                cboQuyen.SelectedIndex = -1;
                txtMK.UseSystemPasswordChar = true;
                dgvDS.ClearSelection();
                CapNhatSoLuongYeuCau();
                txtTenDN.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
