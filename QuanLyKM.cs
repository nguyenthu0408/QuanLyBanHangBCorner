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
    public partial class QuanLyKM : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLyKM(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void QuanLyKM_Load(object sender, EventArgs e)
        {
            try
            {
                string sql = @"
            UPDATE CTKhuyenMai
            SET TinhTrang = 0
            WHERE KetThuc < GETDATE() AND (TinhTrang = 1 OR TinhTrang IS NULL);

            UPDATE CTKhuyenMai
            SET TinhTrang = 1
            WHERE GETDATE() BETWEEN BatDau AND KetThuc;
        ";

                kn.ThucThiKhongTraVe(sql, null);
                LogHelper.WriteLog("Đã cập nhật trạng thái khuyến mãi khi mở ứng dụng.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tình trạng khuyến mãi: " + ex.Message);
                LogHelper.WriteLog("Lỗi cập nhật trạng thái khuyến mãi: " + ex.Message);
            }
            dgvDSKM.CellClick += dgvDSKM_CellClick;
            LoadDanhSachKhuyenMai();
            dtpBatDau.Format = DateTimePickerFormat.Custom;
            dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtpBatDau.ShowUpDown = true;

            dtpKetThuc.Format = DateTimePickerFormat.Custom;
            dtpKetThuc.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtpKetThuc.ShowUpDown = true;
            LoadDanhMuc();
            txtMaKM.ReadOnly = true; 
            txtMaKM.BackColor = Color.MistyRose; 
            txtMaKM.ForeColor = Color.Gray; 
            TaoMaKhuyenMaiMoi();
            LoadThongTinTimKiem();
        }
        private void LoadThongTinTimKiem()
        {
            try
            {
                string sqlKM = "SELECT Ma_CT, Ten_CT FROM CTKhuyenMai";
                DataTable dtKM = kn.LayDuLieu(sqlKM);
                AutoCompleteStringCollection autoMaCT = new AutoCompleteStringCollection();
                AutoCompleteStringCollection autoTenCT = new AutoCompleteStringCollection();

                foreach (DataRow row in dtKM.Rows)
                {
                    autoMaCT.Add(row["Ma_CT"].ToString());
                    autoTenCT.Add(row["Ten_CT"].ToString());
                }

                txtTKMaKM.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKMaKM.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKMaKM.AutoCompleteCustomSource = autoMaCT;

                txtTKTenKM.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtTKTenKM.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtTKTenKM.AutoCompleteCustomSource = autoTenCT;

                string sqlDM = "SELECT Ma_Dm, Ten_Dm FROM DMSanPham";
                DataTable dtDM = kn.LayDuLieu(sqlDM);

                cboTKDMKM.DataSource = dtDM;
                cboTKDMKM.DisplayMember = "Ten_Dm";
                cboTKDMKM.ValueMember = "Ma_Dm";
                cboTKDMKM.SelectedIndex = -1;

                cboTinhTrangKM.Items.Clear();
                cboTinhTrangKM.Items.Add("Còn hiệu lực");
                cboTinhTrangKM.Items.Add("Hết hiệu lực");
                cboTinhTrangKM.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin tìm kiếm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void TaoMaKhuyenMaiMoi()
        {
            try
            {
                string sql = "SELECT TOP 1 Ma_CT FROM CTKhuyenMai ORDER BY Ma_CT DESC";
                DataTable dt = kn.LayDuLieu(sql);

                string maMoi = "M0001";

                if (dt.Rows.Count > 0)
                {
                    string maCu = dt.Rows[0]["Ma_CT"].ToString(); 
                    int so = int.Parse(maCu.Substring(1)); 
                    maMoi = "M" + (so + 1).ToString("D4"); 
                }

                txtMaKM.Text = maMoi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo mã khuyến mãi mới: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadDanhMuc()
        {
            try
            {
                string sql = "SELECT Ma_Dm, Ten_Dm FROM DMSanPham";
                DataTable dt = kn.LayDuLieu(sql);

                cboThuocDM.DataSource = dt;
                cboThuocDM.DisplayMember = "Ten_Dm"; 
                cboThuocDM.ValueMember = "Ma_Dm";   
                cboThuocDM.SelectedIndex = -1;     
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string TaoMaMoi(string tenBang, string cotMa, string kyTuDau)
        {
            string sql = $"SELECT TOP 1 {cotMa} FROM {tenBang} ORDER BY {cotMa} DESC";
            DataTable dt = kn.LayDuLieu(sql);

            if (dt.Rows.Count > 0)
            {
                string maCu = dt.Rows[0][cotMa].ToString();
                int so = int.Parse(maCu.Substring(1)) + 1;
                return kyTuDau + so.ToString("D4");
            }
            else
            {
                return kyTuDau + "0001";
            }
        }
        private void ResetForm()
        {
            txtTenKM.Clear();
            txtChietKhauKM.Clear();
            txtMoTaKM.Clear();
            txtSLKM.Clear();
            txtToiThieu.Clear();
            txtToiDa.Clear();

            dtpBatDau.Value = DateTime.Now;
            dtpKetThuc.Value = DateTime.Now;

            cboThuocDM.SelectedIndex = -1;

            chkConHieuLuc.Checked = false;

            TaoMaKhuyenMaiMoi();

            txtTenKM.Focus();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maCT = txtMaKM.Text.Trim();
                string tenCT = txtTenKM.Text.Trim();
                decimal chietKhau = Math.Round(decimal.Parse(txtChietKhauKM.Text.Trim()), 2);
                DateTime batDau = dtpBatDau.Value;
                DateTime ketThuc = dtpKetThuc.Value;
                string moTa = string.IsNullOrWhiteSpace(txtMoTaKM.Text) ? null : txtMoTaKM.Text.Trim();
                int? soLuong = string.IsNullOrWhiteSpace(txtSLKM.Text) ? (int?)null : int.Parse(txtSLKM.Text.Trim());
                int? toiThieu = string.IsNullOrWhiteSpace(txtToiThieu.Text) ? (int?)null : int.Parse(txtToiThieu.Text.Trim());
                int? toiDa = string.IsNullOrWhiteSpace(txtToiDa.Text) ? (int?)null : int.Parse(txtToiDa.Text.Trim());
                bool tinhTrang = chkConHieuLuc.Checked;

                string sqlCheck = "SELECT COUNT(*) FROM CTKhuyenMai WHERE Ma_CT = @Ma_CT";
                SqlParameter[] pCheck = { new SqlParameter("@Ma_CT", maCT) };
                int exists = Convert.ToInt32(kn.LayGiaTriDon(sqlCheck, pCheck));

                if (exists > 0)
                {
                    MessageBox.Show("Mã khuyến mãi đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sqlInsert = @"
            INSERT INTO CTKhuyenMai (Ma_CT, Ten_CT, ChietKhau_CT, BatDau, KetThuc, Mota_CT, Soluong_CT, TinhTrang)
            VALUES (@Ma_CT, @Ten_CT, @ChietKhau_CT, @BatDau, @KetThuc, @Mota_CT, @Soluong_CT, @TinhTrang)";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@Ma_CT", maCT),
            new SqlParameter("@Ten_CT", tenCT),
            new SqlParameter("@ChietKhau_CT", chietKhau),
            new SqlParameter("@BatDau", batDau),
            new SqlParameter("@KetThuc", ketThuc),
            new SqlParameter("@Mota_CT", (object)moTa ?? DBNull.Value),
            new SqlParameter("@Soluong_CT", (object)soLuong ?? DBNull.Value),
            new SqlParameter("@TinhTrang", tinhTrang)
                };
                kn.ThucThiKhongTraVe(sqlInsert, parameters);

                LogHelper.WriteLog($"[{nguoiDangNhap}] ➕ Thêm chương trình KM {maCT} - {tenCT}");

                ThemDieuKienChoKM(maCT, toiThieu, toiDa);

                LoadDanhSachKhuyenMai();
                ResetForm();
                MessageBox.Show("Thêm khuyến mãi thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ThemDieuKienChoKM(string maCT, int? toiThieu, int? toiDa)
        {
            try
            {
                string maDK = "";

                if (cboThuocDM.SelectedIndex != -1)
                {
                    string tenDM = cboThuocDM.Text.Trim().ToLower();
                    string tenDK = $"Thuộc danh mục {tenDM}";
                    string motaDK = $"Sản phẩm phải thuộc danh mục {tenDM}";

                    string sqlCheck = "SELECT Ma_DK FROM DieuKien WHERE Ten_DK = @Ten_DK";
                    DataTable dt = kn.LayDuLieu(sqlCheck, new SqlParameter[]
{
    new SqlParameter("@Ten_DK", tenDK)
});
                    if (dt.Rows.Count > 0)
                        maDK = dt.Rows[0]["Ma_DK"].ToString();
                    else
                    {
                        maDK = TaoMaMoi("DieuKien", "Ma_DK", "D");
                        string sqlInsert = "INSERT INTO DieuKien (Ma_DK, Ten_DK, Mota_DK) VALUES (@Ma_DK, @Ten_DK, @Mota_DK)";
                        kn.ThucThiKhongTraVe(sqlInsert, new SqlParameter[]
                        {
                    new SqlParameter("@Ma_DK", maDK),
                    new SqlParameter("@Ten_DK", tenDK),
                    new SqlParameter("@Mota_DK", motaDK)
                        });
                    }

                    string sqlIns = @"
                MERGE CTKM_DK AS target
                USING (SELECT @Ma_CT AS Ma_CT, @Ma_DK AS Ma_DK) AS src
                ON target.Ma_CT = src.Ma_CT AND target.Ma_DK = src.Ma_DK
                WHEN MATCHED THEN 
                    UPDATE SET ToiDa = @ToiDa, ToiThieu = @ToiThieu
                WHEN NOT MATCHED THEN
                    INSERT (Ma_CT, Ma_DK, ToiDa, ToiThieu) VALUES (@Ma_CT, @Ma_DK, @ToiDa, @ToiThieu);";
                    kn.ThucThiKhongTraVe(sqlIns, new SqlParameter[]
                    {
                new SqlParameter("@Ma_CT", maCT),
                new SqlParameter("@Ma_DK", maDK),
                new SqlParameter("@ToiDa", (object)toiDa ?? DBNull.Value),
                new SqlParameter("@ToiThieu", (object)toiThieu ?? DBNull.Value)
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm điều kiện cho khuyến mãi: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadDanhSachKhuyenMai()
        {
            try
            {
                string sql = @"
SELECT DISTINCT 
    CT.Ma_CT AS [Mã KM], 
    CT.Ten_CT AS [Tên KM], 
    CT.ChietKhau_CT AS [Chiết khấu], 
    CT.BatDau AS [Bắt đầu], 
    CT.KetThuc AS [Kết thúc], 
    CT.Soluong_CT AS [Số lượng], 
    DK.Ten_DK AS [Điều kiện],
    CASE 
        WHEN CT.TinhTrang = 1 THEN N'Còn hiệu lực'
        ELSE N'Hết hiệu lực'
    END AS [Tình trạng]
FROM CTKhuyenMai CT
LEFT JOIN CTKM_DK CDK ON CT.Ma_CT = CDK.Ma_CT
LEFT JOIN DieuKien DK ON CDK.Ma_DK = DK.Ma_DK
ORDER BY CT.Ma_CT DESC";

                DataTable dt = kn.LayDuLieu(sql);
                dgvDSKM.DataSource = dt;

                dgvDSKM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDSKM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDSKM.MultiSelect = false;
                dgvDSKM.ReadOnly = true;
                dgvDSKM.AllowUserToAddRows = false;
                dgvDSKM.AllowUserToResizeRows = false;
                dgvDSKM.RowHeadersVisible = false;

                dgvDSKM.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSKM.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                dgvDSKM.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                dgvDSKM.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSKM.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSKM.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSKM.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSKM.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSKM.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvDSKM.Columns["Chiết khấu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSKM.Columns["Chiết khấu"].DefaultCellStyle.Format = "P2";
                dgvDSKM.Columns["Số lượng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgvDSKM.Columns["Mã KM"].Width = 80;
                dgvDSKM.Columns["Tên KM"].Width = 200;
                dgvDSKM.Columns["Chiết khấu"].Width = 90;
                dgvDSKM.Columns["Bắt đầu"].Width = 100;
                dgvDSKM.Columns["Kết thúc"].Width = 100;
                dgvDSKM.Columns["Số lượng"].Width = 80;
                dgvDSKM.Columns["Điều kiện"].Width = 180;
                dgvDSKM.Columns["Tình trạng"].Width = 120;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách khuyến mãi: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnTimNCC_Click(object sender, EventArgs e)
        {
            
        }
        string originalChietKhau = "";
        string originalToiThieu = "";
        string originalToiDa = "";
        string originalDanhMuc = "";
        private void dgvDSKM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDSKM.Rows[e.RowIndex];
                string maCT = row.Cells["Mã KM"].Value?.ToString();

                string sql = @"
SELECT CT.*, CDK.ToiThieu, CDK.ToiDa, DK.Ma_DK, DK.Ten_DK, DM.Ma_Dm
FROM CTKhuyenMai CT
LEFT JOIN CTKM_DK CDK ON CT.Ma_CT = CDK.Ma_CT
LEFT JOIN DieuKien DK ON CDK.Ma_DK = DK.Ma_DK
LEFT JOIN DMSanPham DM ON DK.Ten_DK LIKE N'%'+DM.Ten_Dm+'%'
WHERE CT.Ma_CT = @Ma_CT";

                SqlParameter[] p = { new SqlParameter("@Ma_CT", maCT) };
                DataTable dt = kn.LayDuLieu(sql, p);

                if (dt.Rows.Count > 0)
                {
                    DataRow data = dt.Rows[0];
                    txtMaKM.Text = data["Ma_CT"].ToString();
                    txtTenKM.Text = data["Ten_CT"].ToString();
                    txtChietKhauKM.Text = data["ChietKhau_CT"].ToString();
                    txtMoTaKM.Text = data["Mota_CT"]?.ToString() ?? "";
                    txtSLKM.Text = data["Soluong_CT"]?.ToString() ?? "";
                    txtToiThieu.Text = data["ToiThieu"]?.ToString() ?? "";
                    txtToiDa.Text = data["ToiDa"]?.ToString() ?? "";

                    dtpBatDau.Value = data["BatDau"] != DBNull.Value ? Convert.ToDateTime(data["BatDau"]) : DateTime.Now;
                    dtpKetThuc.Value = data["KetThuc"] != DBNull.Value ? Convert.ToDateTime(data["KetThuc"]) : DateTime.Now;
                    chkConHieuLuc.Checked = data["TinhTrang"] != DBNull.Value && Convert.ToBoolean(data["TinhTrang"]);

                    if (data["Ma_Dm"] != DBNull.Value)
                        cboThuocDM.SelectedValue = data["Ma_Dm"];
                    else
                        cboThuocDM.SelectedIndex = -1;

                    originalChietKhau = txtChietKhauKM.Text;
                    originalToiThieu = txtToiThieu.Text;
                    originalToiDa = txtToiDa.Text;
                    originalDanhMuc = cboThuocDM.Text;
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maKM = txtMaKM.Text.Trim();
                if (string.IsNullOrEmpty(maKM))
                {
                    MessageBox.Show("Vui lòng chọn chương trình khuyến mãi cần sửa.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn sửa chương trình khuyến mãi này?",
                    "Xác nhận sửa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                string sqlCheck = "SELECT COUNT(*) FROM HoaDon WHERE Ma_CT = @Ma_CT";
                SqlParameter[] pr = { new SqlParameter("@Ma_CT", maKM) };
                int usedInHD = Convert.ToInt32(kn.ThucThiCoTraVe(sqlCheck, pr) ?? 0);

                if (usedInHD > 0)
                {
                    bool daSuaChietKhau = txtChietKhauKM.Text != originalChietKhau;
                    bool daSuaToiThieu = txtToiThieu.Text != originalToiThieu;
                    bool daSuaToiDa = txtToiDa.Text != originalToiDa;
                    bool daSuaDanhMuc = cboThuocDM.Text != originalDanhMuc;

                    if (daSuaChietKhau || daSuaToiThieu || daSuaToiDa || daSuaDanhMuc)
                    {
                        MessageBox.Show(
                            "Chương trình khuyến mãi này đã được áp dụng trong hóa đơn!\n" +
                            "Bạn không được phép thay đổi chiết khấu, điều kiện hoặc danh mục.",
                            "Không được phép sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning
                        );

                        txtChietKhauKM.Text = originalChietKhau;
                        txtToiThieu.Text = originalToiThieu;
                        txtToiDa.Text = originalToiDa;
                        cboThuocDM.Text = originalDanhMuc;
                        return;
                    }
                }

                string sqlUpdateCTKM = @"
UPDATE CTKhuyenMai
SET Ten_CT = @Ten_CT,
    Mota_CT = @Mota_CT,
    Soluong_CT = @Soluong_CT,
    BatDau = @BatDau,
    KetThuc = @KetThuc,
    TinhTrang = @TinhTrang
WHERE Ma_CT = @Ma_CT";

                SqlParameter[] parametersCTKM = new SqlParameter[]
                {
            new SqlParameter("@Ten_CT", txtTenKM.Text.Trim()),
            new SqlParameter("@Mota_CT", string.IsNullOrWhiteSpace(txtMoTaKM.Text) ? (object)DBNull.Value : txtMoTaKM.Text.Trim()),
            new SqlParameter("@Soluong_CT", string.IsNullOrWhiteSpace(txtSLKM.Text) ? (object)DBNull.Value : txtSLKM.Text.Trim()),
            new SqlParameter("@BatDau", dtpBatDau.Value),
            new SqlParameter("@KetThuc", dtpKetThuc.Value),
            new SqlParameter("@TinhTrang", chkConHieuLuc.Checked ? 1 : 0),
            new SqlParameter("@Ma_CT", maKM)
                };

                int kq = kn.ThucThiKhongTraVe(sqlUpdateCTKM, parametersCTKM);

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thông tin khuyến mãi thành công!",
                                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng {nguoiDangNhap} đã sửa CTKM: {maKM}");
                    LoadDanhSachKhuyenMai(); 
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu nào được cập nhật.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa khuyến mãi: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi sửa CTKM: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maKM = txtMaKM.Text.Trim();

                if (string.IsNullOrEmpty(maKM))
                {
                    MessageBox.Show("Vui lòng chọn chương trình khuyến mãi cần xóa.", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sqlCheckHD = "SELECT COUNT(*) FROM HoaDon WHERE RTRIM(Ma_CT) = @Ma_CT";
                SqlParameter[] paramCheck = { new SqlParameter("@Ma_CT", maKM) };
                int usedInHD = Convert.ToInt32(kn.ThucThiCoTraVe(sqlCheckHD, paramCheck) ?? 0);

                if (usedInHD > 0)
                {
                    MessageBox.Show("Chương trình khuyến mãi này đã được áp dụng trong hóa đơn.\n" +
                                    "Không thể xóa!", "Không được phép xóa",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa chương trình khuyến mãi {maKM}?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                string sqlDeleteDK = "DELETE FROM CTKM_DK WHERE RTRIM(Ma_CT) = @Ma_CT";
                SqlParameter[] paramDK = { new SqlParameter("@Ma_CT", maKM) };
                kn.ThucThiKhongTraVe(sqlDeleteDK, paramDK);

                string sqlDeleteCT = "DELETE FROM CTKhuyenMai WHERE RTRIM(Ma_CT) = @Ma_CT";
                SqlParameter[] paramCT = { new SqlParameter("@Ma_CT", maKM) };
                int kq = kn.ThucThiKhongTraVe(sqlDeleteCT, paramCT);

                if (kq > 0)
                {
                    MessageBox.Show("Xóa chương trình khuyến mãi thành công!", "Thành công",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogHelper.WriteLog($"Người dùng {nguoiDangNhap} đã xóa CTKM: {maKM}");
                    LoadDanhSachKhuyenMai();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy chương trình khuyến mãi để xóa.", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa khuyến mãi: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogHelper.WriteLog("Lỗi xóa CTKM: " + ex.Message);
            }
        }

        private void btnTimNCC_Click_1(object sender, EventArgs e)
        {
            try
            {
                string maKM = txtTKMaKM.Text.Trim();
                string tenKM = txtTKTenKM.Text.Trim();
                string tenDM = cboTKDMKM.SelectedIndex != -1 ? cboTKDMKM.Text.Trim().ToLower() : "";
                string tinhTrang = cboTinhTrangKM.SelectedIndex != -1 ? cboTinhTrangKM.Text : "";

                string sql = @"
SELECT DISTINCT 
    CT.Ma_CT AS [Mã KM], 
    CT.Ten_CT AS [Tên KM], 
    CT.ChietKhau_CT AS [Chiết khấu], 
    CT.BatDau AS [Bắt đầu], 
    CT.KetThuc AS [Kết thúc], 
    CT.Soluong_CT AS [Số lượng], 
    DK.Ten_DK AS [Điều kiện],
    CASE 
        WHEN GETDATE() BETWEEN CT.BatDau AND CT.KetThuc 
             AND (CT.Soluong_CT IS NULL OR CT.Soluong_CT > 0) THEN N'Còn hiệu lực'
        ELSE N'Hết hiệu lực'
    END AS [Tình trạng]
FROM CTKhuyenMai CT
LEFT JOIN CTKM_DK CDK ON CT.Ma_CT = CDK.Ma_CT
LEFT JOIN DieuKien DK ON CDK.Ma_DK = DK.Ma_DK
WHERE 1=1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrEmpty(maKM))
                {
                    sql += " AND CT.Ma_CT LIKE @Ma_CT";
                    parameters.Add(new SqlParameter("@Ma_CT", "%" + maKM + "%"));
                }

                if (!string.IsNullOrEmpty(tenKM))
                {
                    sql += " AND CT.Ten_CT LIKE @Ten_CT";
                    parameters.Add(new SqlParameter("@Ten_CT", "%" + tenKM + "%"));
                }

                if (!string.IsNullOrEmpty(tenDM))
                {
                    sql += " AND DK.Ten_DK LIKE @Ten_DK";
                    parameters.Add(new SqlParameter("@Ten_DK", "%" + tenDM + "%"));
                }

                if (!string.IsNullOrEmpty(tinhTrang))
                {
                    if (tinhTrang == "Còn hiệu lực")
                    {
                        sql += @" AND GETDATE() BETWEEN CT.BatDau AND CT.KetThuc
                          AND (CT.Soluong_CT IS NULL OR CT.Soluong_CT > 0)";
                    }
                    else if (tinhTrang == "Hết hiệu lực")
                    {
                        sql += @" AND (GETDATE() < CT.BatDau OR GETDATE() > CT.KetThuc OR CT.Soluong_CT <= 0)";
                    }
                }

                DataTable dt = kn.LayDuLieu(sql, parameters.ToArray());

                if (dt.Rows.Count > 0)
                {
                    dgvDSKM.DataSource = dt;

                    dgvDSKM.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvDSKM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDSKM.MultiSelect = false;
                    dgvDSKM.ReadOnly = true;
                    dgvDSKM.AllowUserToAddRows = false;
                    dgvDSKM.AllowUserToResizeRows = false;
                    dgvDSKM.RowHeadersVisible = false;

                    dgvDSKM.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDSKM.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Bold);
                    dgvDSKM.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                    dgvDSKM.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                    dgvDSKM.DefaultCellStyle.ForeColor = Color.Black;
                    dgvDSKM.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    dgvDSKM.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                    dgvDSKM.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                    dgvDSKM.DefaultCellStyle.SelectionForeColor = Color.Black;

                    dgvDSKM.Columns["Chiết khấu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDSKM.Columns["Chiết khấu"].DefaultCellStyle.Format = "P2";
                    dgvDSKM.Columns["Số lượng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDSKM.Columns["Tình trạng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvDSKM.Columns["Mã KM"].Width = 80;
                    dgvDSKM.Columns["Tên KM"].Width = 200;
                    dgvDSKM.Columns["Chiết khấu"].Width = 90;
                    dgvDSKM.Columns["Bắt đầu"].Width = 100;
                    dgvDSKM.Columns["Kết thúc"].Width = 100;
                    dgvDSKM.Columns["Số lượng"].Width = 80;
                    dgvDSKM.Columns["Điều kiện"].Width = 180;
                    dgvDSKM.Columns["Tình trạng"].Width = 120;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khuyến mãi phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvDSKM.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm khuyến mãi: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTKMaKM.Clear();
            txtTKTenKM.Clear();
            cboTKDMKM.SelectedIndex = -1;
            cboTinhTrangKM.SelectedIndex = -1;
            ResetForm();
            LoadDanhSachKhuyenMai();
        }
    }
}
