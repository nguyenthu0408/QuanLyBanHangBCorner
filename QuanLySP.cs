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
    public partial class QuanLySP : Form
    {
        KetNoi kn = new KetNoi();
        private string nguoiDangNhap;
        public QuanLySP(string tenDN)
        {
            InitializeComponent();
            nguoiDangNhap = tenDN;
        }

        private void QuanLySP_Load(object sender, EventArgs e)
        {
            cboDMSP.SelectedIndexChanged += cboDMSP_SelectedIndexChanged;
            txtMaSP.ReadOnly = true; 
            txtMaSP.BackColor = Color.MistyRose;
            txtMaSP.ForeColor = Color.Gray; 
            HienThiDanhSachSP();
            DataTable dt = kn.LayDuLieu("SELECT Ma_Sp, Ten_Sp FROM SanPham");
            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                maList.Add(r["Ma_Sp"].ToString());
            txtTKMaSP.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKMaSP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKMaSP.AutoCompleteCustomSource = maList;
            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
                tenList.Add(r["Ten_Sp"].ToString());
            txtTKTenSP.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTKTenSP.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtTKTenSP.AutoCompleteCustomSource = tenList;
            try
            {
                string sqlDM = "SELECT Ma_Dm, Ten_Dm FROM DMSanPham";
                DataTable dtDM = kn.LayDuLieu(sqlDM);

                // cboTKDMSP
                cboTKDMSP.DataSource = dtDM.Copy();
                cboTKDMSP.DisplayMember = "Ten_Dm";
                cboTKDMSP.ValueMember = "Ma_Dm";
                cboTKDMSP.SelectedIndex = -1;

                // cboDMSP
                cboDMSP.DataSource = dtDM.Copy();
                cboDMSP.DisplayMember = "Ten_Dm";
                cboDMSP.ValueMember = "Ma_Dm";
                cboDMSP.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            try
            {
                string sqlNCC = "SELECT Ma_Ncc, Ten_Ncc FROM NCC";
                DataTable dtNCC = kn.LayDuLieu(sqlNCC);

                cboNCCSP.DataSource = dtNCC;
                cboNCCSP.DisplayMember = "Ten_Ncc";  
                cboNCCSP.ValueMember = "Ma_Ncc";     
                cboNCCSP.SelectedIndex = -1;        
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhà cung cấp: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cboTinhTrangSP.Items.Clear();
            cboTinhTrangSP.Items.Add("Còn hàng");
            cboTinhTrangSP.Items.Add("Hết hàng");
            cboTinhTrangSP.Items.Add("Đang kinh doanh");
            cboTinhTrangSP.Items.Add("Ngừng kinh doanh");
            cboTinhTrangSP.SelectedIndex = -1; 
        }
        private void HienThiDanhSachSP()
        {
            try
            {
                string sql = @"SELECT 
                            Ma_Sp AS [Mã SP], 
                            Ten_Sp AS [Tên SP], 
                            Ma_Ncc AS [Mã NCC],
                            Ma_Dm AS [Mã DM],
                            Mausac_Sp AS [Màu sắc], 
                            Dvt_Sp AS [ĐVT], 
                            Slton_Sp AS [SL tồn], 
                            Giaban_Sp AS [Giá bán], 
                            Mota_Sp AS [Mô tả],
                            TrangThai AS [Còn hàng],
                            TinhTrangKD AS [Đang kinh doanh]
                       FROM SanPham";

                DataTable dt = kn.LayDuLieu(sql);
                dgvDSSP.DataSource = dt;
                dgvDSSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDSSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
                dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSSP.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Format = "N0";
                dgvDSSP.Columns["Còn hàng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Đang kinh doanh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Mã SP"].Width = 80;
                dgvDSSP.Columns["Tên SP"].Width = 200;
                dgvDSSP.Columns["Mã NCC"].Width = 90;
                dgvDSSP.Columns["Mã DM"].Width = 80;
                dgvDSSP.Columns["Màu sắc"].Width = 80;
                dgvDSSP.Columns["ĐVT"].Width = 60;
                dgvDSSP.Columns["SL tồn"].Width = 80;
                dgvDSSP.Columns["Giá bán"].Width = 80;
                dgvDSSP.Columns["Mô tả"].Width = 240;
                dgvDSSP.Columns["Còn hàng"].Width = 70;
                dgvDSSP.Columns["Đang kinh doanh"].Width = 140;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimNCC_Click(object sender, EventArgs e)
        {
            
        }

        private void cboDMSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoadSP) return;
            if (cboDMSP.SelectedIndex == -1 || cboDMSP.SelectedValue == null)
            {
                txtMaSP.Clear();
                return;
            }

            string maDM = cboDMSP.SelectedValue.ToString();

            try
            {
                string sql = $"SELECT TOP 1 Ma_Sp FROM SanPham WHERE Ma_Dm = '{maDM}' ORDER BY Ma_Sp DESC";
                DataTable dt = kn.LayDuLieu(sql);

                string maMoi;

                if (dt.Rows.Count > 0)
                {
                    string maCu = dt.Rows[0]["Ma_Sp"].ToString();

                    string soPhan = maCu.Substring(maDM.Length);
                    int soMoi = int.Parse(soPhan) + 1;

                    maMoi = maDM + soMoi.ToString("D4");
                }
                else
                {
                    maMoi = maDM + "0001";
                }

                txtMaSP.Text = maMoi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo mã sản phẩm mới: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearFormSP()
        {
            txtTenSP.Clear();
            txtMoTaSP.Clear();
            txtMauSacSP.Clear();
            txtSLSP.Clear();
            txtDVTSP.Clear();
            txtGiaBanSP.Clear();

            cboDMSP.SelectedIndex = -1;
            cboNCCSP.SelectedIndex = -1;
            chkDangKD.Checked = false;
            txtTenSP.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maSP = txtMaSP.Text.Trim();
                string tenSP = txtTenSP.Text.Trim();
                string moTa = string.IsNullOrWhiteSpace(txtMoTaSP.Text) ? null : txtMoTaSP.Text.Trim();
                string mauSac = txtMauSacSP.Text.Trim();
                int soLuong;
                if (!int.TryParse(txtSLSP.Text.Trim(), out soLuong))
                {
                    MessageBox.Show("Số lượng không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string dvt = txtDVTSP.Text.Trim();
                decimal giaBan;
                if (!decimal.TryParse(txtGiaBanSP.Text.Trim(), out giaBan))
                {
                    MessageBox.Show("Giá bán không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool trangThai = soLuong > 0; 
                bool tinhTrangKD = chkDangKD.Checked; 

                if (string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(tenSP) || cboDMSP.SelectedIndex == -1 || cboNCCSP.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin bắt buộc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sqlCheck = "SELECT COUNT(*) FROM SanPham WHERE Ma_Sp = @MaSP";
                SqlParameter[] prCheck = { new SqlParameter("@MaSP", maSP) };
                int tonTai = Convert.ToInt32(kn.LayGiaTriDon(sqlCheck, prCheck));

                if (tonTai > 0)
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sqlNCC = "SELECT Ma_Ncc FROM NCC WHERE Ten_Ncc = @TenNCC";
                SqlParameter[] prNCC = { new SqlParameter("@TenNCC", cboNCCSP.Text) };
                object maNccObj = kn.LayGiaTriDon(sqlNCC, prNCC);
                if (maNccObj == null)
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp tương ứng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string maNCC = maNccObj.ToString();

                string sqlDM = "SELECT Ma_Dm FROM DMSanPham WHERE Ten_Dm = @TenDM";
                SqlParameter[] prDM = { new SqlParameter("@TenDM", cboDMSP.Text) };
                object maDmObj = kn.LayGiaTriDon(sqlDM, prDM);
                if (maDmObj == null)
                {
                    MessageBox.Show("Không tìm thấy danh mục tương ứng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string maDM = maDmObj.ToString();

                string sqlInsert = @"INSERT INTO SanPham
                            (Ma_Sp, Ten_Sp, Mota_Sp, Mausac_Sp, Slton_Sp, TrangThai, Ma_Ncc, Ma_Dm, Dvt_Sp, Giaban_Sp, TinhTrangKD)
                             VALUES (@MaSP, @TenSP, @MoTa, @MauSac, @SoLuong, @TrangThai, @MaNCC, @MaDM, @DVT, @GiaBan, @TinhTrangKD)";

                SqlParameter[] prInsert = {
            new SqlParameter("@MaSP", maSP),
            new SqlParameter("@TenSP", tenSP),
            new SqlParameter("@MoTa", (object)moTa ?? DBNull.Value),
            new SqlParameter("@MauSac", mauSac),
            new SqlParameter("@SoLuong", soLuong),
            new SqlParameter("@TrangThai", trangThai),
            new SqlParameter("@MaNCC", maNCC),
            new SqlParameter("@MaDM", maDM),
            new SqlParameter("@DVT", dvt),
            new SqlParameter("@GiaBan", giaBan),
            new SqlParameter("@TinhTrangKD", tinhTrangKD)
        };

                int kq = kn.ThucThiKhongTraVe(sqlInsert, prInsert);

                if (kq > 0)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDanhSachSP();
                    ClearFormSP();
                    cboDMSP_SelectedIndexChanged(null, null);

                    LogHelper.WriteLog($"[{nguoiDangNhap}] Thêm sản phẩm: {maSP} - {tenSP}");
                }
                else
                {
                    MessageBox.Show("Không thể thêm sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool dangLoadSP = false;
        private void dgvDSSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maSP = txtMaSP.Text.Trim();
                if (string.IsNullOrEmpty(maSP))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Bạn có chắc chắn muốn cập nhật thông tin sản phẩm này?",
                    "Xác nhận sửa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                    return;

                string sqlOld = @"SELECT Ten_Sp, Mota_Sp, Mausac_Sp, Slton_Sp, Dvt_Sp, Giaban_Sp, 
                          Ma_Ncc, Ma_Dm, TinhTrangKD
                          FROM SanPham WHERE Ma_Sp = @MaSP";
                SqlParameter[] prOld = { new SqlParameter("@MaSP", maSP) };
                DataTable dtOld = kn.LayDuLieu(sqlOld, prOld);

                if (dtOld.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm trong CSDL!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow old = dtOld.Rows[0];

                string tenSP = txtTenSP.Text.Trim();
                string moTa = string.IsNullOrWhiteSpace(txtMoTaSP.Text) ? null : txtMoTaSP.Text.Trim();
                string mauSac = txtMauSacSP.Text.Trim();
                int slton;
                if (!int.TryParse(txtSLSP.Text.Trim(), out slton))
                {
                    MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string dvt = txtDVTSP.Text.Trim();
                decimal giaBan;
                if (!decimal.TryParse(txtGiaBanSP.Text.Trim(), out giaBan))
                {
                    MessageBox.Show("Giá bán không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNCC = cboNCCSP.SelectedValue?.ToString() ?? "";
                string maDM = cboDMSP.SelectedValue?.ToString() ?? "";
                bool tinhTrangKD = chkDangKD.Checked;

                bool coThayDoi =
                    tenSP != old["Ten_Sp"].ToString().Trim() ||
                    (moTa ?? "") != (old["Mota_Sp"] == DBNull.Value ? "" : old["Mota_Sp"].ToString().Trim()) ||
                    mauSac != old["Mausac_Sp"].ToString().Trim() ||
                    slton != Convert.ToInt32(old["Slton_Sp"]) ||
                    dvt != old["Dvt_Sp"].ToString().Trim() ||
                    giaBan != Convert.ToDecimal(old["Giaban_Sp"]) ||
                    maNCC != old["Ma_Ncc"].ToString().Trim() ||
                    maDM != old["Ma_Dm"].ToString().Trim() ||
                    tinhTrangKD != Convert.ToBoolean(old["TinhTrangKD"]);

                if (!coThayDoi)
                {
                    MessageBox.Show("Không có thay đổi nào để cập nhật.\nVui lòng sửa thông tin trước khi lưu!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string sqlUpdate = @"UPDATE SanPham
                             SET Ten_Sp = @TenSP,
                                 Mota_Sp = @MoTa,
                                 Mausac_Sp = @MauSac,
                                 Slton_Sp = @SLTon,
                                 Dvt_Sp = @DVT,
                                 Giaban_Sp = @GiaBan,
                                 Ma_Ncc = @MaNCC,
                                 Ma_Dm = @MaDM,
                                 TinhTrangKD = @TinhTrangKD,
                                 TrangThai = @TrangThai
                             WHERE Ma_Sp = @MaSP";

                bool trangThai = slton > 0;

                SqlParameter[] prUpdate = {
            new SqlParameter("@TenSP", tenSP),
            new SqlParameter("@MoTa", (object)moTa ?? DBNull.Value),
            new SqlParameter("@MauSac", mauSac),
            new SqlParameter("@SLTon", slton),
            new SqlParameter("@DVT", dvt),
            new SqlParameter("@GiaBan", giaBan),
            new SqlParameter("@MaNCC", maNCC),
            new SqlParameter("@MaDM", maDM),
            new SqlParameter("@TinhTrangKD", tinhTrangKD),
            new SqlParameter("@TrangThai", trangThai),
            new SqlParameter("@MaSP", maSP)
        };

                int kq = kn.ThucThiKhongTraVe(sqlUpdate, prUpdate);

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDanhSachSP();
                    LogHelper.WriteLog($"[{nguoiDangNhap}] Cập nhật sản phẩm: {maSP} - {tenSP}");
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật sản phẩm!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maSP = txtMaSP.Text.Trim();

                if (string.IsNullOrEmpty(maSP))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tenSP = txtTenSP.Text.Trim();

                string sqlCheck = "SELECT COUNT(*) FROM CTHD WHERE Ma_Sp = @MaSP";
                SqlParameter[] prCheck = { new SqlParameter("@MaSP", maSP) };
                int soLanXuatHien = Convert.ToInt32(kn.LayGiaTriDon(sqlCheck, prCheck));

                if (soLanXuatHien > 0)
                {
                    MessageBox.Show("Sản phẩm này đã có trong chi tiết hóa đơn, không thể xóa!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dlg = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {maSP} không?",
                                                   "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dlg == DialogResult.Yes)
                {
                    string sqlDelete = "DELETE FROM SanPham WHERE Ma_Sp = @MaSP";
                    SqlParameter[] prDelete = { new SqlParameter("@MaSP", maSP) };
                    int kq = kn.ThucThiKhongTraVe(sqlDelete, prDelete);

                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HienThiDanhSachSP();
                        ClearFormSP();

                        LogHelper.WriteLog($"[{nguoiDangNhap}] Xóa sản phẩm: {maSP} - {tenSP}");
                    }
                    else
                    {
                        MessageBox.Show("Xóa sản phẩm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void cboNCCSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void txtDVTSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void txtGiaBanSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void chkDangKD_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnTimNCC_Click_1(object sender, EventArgs e)
        {
            try
            {
                bool coDieuKien =
                    !string.IsNullOrWhiteSpace(txtTKMaSP.Text) ||
                    !string.IsNullOrWhiteSpace(txtTKTenSP.Text) ||
                    cboTKDMSP.SelectedIndex != -1 ||
                    cboTinhTrangSP.SelectedIndex != -1;

                if (!coDieuKien)
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một tiêu chí tìm kiếm!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = @"SELECT 
                            Ma_Sp AS [Mã SP], 
                            Ten_Sp AS [Tên SP], 
                            Ma_Ncc AS [Mã NCC],
                            Ma_Dm AS [Mã DM],
                            Mausac_Sp AS [Màu sắc], 
                            Dvt_Sp AS [ĐVT], 
                            Slton_Sp AS [SL tồn], 
                            Giaban_Sp AS [Giá bán], 
                            Mota_Sp AS [Mô tả],
                            TrangThai AS [Còn hàng],
                            TinhTrangKD AS [Đang kinh doanh]
                       FROM SanPham
                       WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(txtTKMaSP.Text))
                    sql += $" AND Ma_Sp LIKE N'%{txtTKMaSP.Text.Trim()}%'";

                if (!string.IsNullOrWhiteSpace(txtTKTenSP.Text))
                    sql += $" AND Ten_Sp LIKE N'%{txtTKTenSP.Text.Trim()}%'";

                if (cboTKDMSP.SelectedIndex != -1)
                    sql += $" AND Ma_Dm = '{cboTKDMSP.SelectedValue}'";

                if (cboTinhTrangSP.SelectedIndex != -1)
                {
                    string tinhTrang = cboTinhTrangSP.SelectedItem.ToString();

                    if (tinhTrang == "Còn hàng")
                        sql += " AND Slton_Sp > 0";
                    else if (tinhTrang == "Hết hàng")
                        sql += " AND Slton_Sp = 0";
                    else if (tinhTrang == "Đang kinh doanh")
                        sql += " AND Tinhtrangkd_Sp = 1";
                    else if (tinhTrang == "Ngừng kinh doanh")
                        sql += " AND Tinhtrangkd_Sp = 0";
                }

                DataTable dt = kn.LayDuLieu(sql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm phù hợp!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dgvDSSP.DataSource = dt;
                dgvDSSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDSSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
                dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSSP.DefaultCellStyle.SelectionForeColor = Color.Black;

                dgvDSSP.DefaultCellStyle.Font = new Font("Times New Roman", 11, FontStyle.Regular);
                dgvDSSP.DefaultCellStyle.ForeColor = Color.Black;
                dgvDSSP.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvDSSP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
                dgvDSSP.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
                dgvDSSP.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvDSSP.Columns["SL tồn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDSSP.Columns["Giá bán"].DefaultCellStyle.Format = "N0";
                dgvDSSP.Columns["Còn hàng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Đang kinh doanh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDSSP.Columns["Mã SP"].Width = 80;
                dgvDSSP.Columns["Tên SP"].Width = 200;
                dgvDSSP.Columns["Mã NCC"].Width = 90;
                dgvDSSP.Columns["Mã DM"].Width = 80;
                dgvDSSP.Columns["Màu sắc"].Width = 80;
                dgvDSSP.Columns["ĐVT"].Width = 60;
                dgvDSSP.Columns["SL tồn"].Width = 80;
                dgvDSSP.Columns["Giá bán"].Width = 80;
                dgvDSSP.Columns["Mô tả"].Width = 240;
                dgvDSSP.Columns["Còn hàng"].Width = 70;
                dgvDSSP.Columns["Đang kinh doanh"].Width = 140;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDSSP_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                dangLoadSP = true;

                string maSP = dgvDSSP.Rows[e.RowIndex].Cells["Mã SP"].Value.ToString();
                string sql = @"SELECT Ma_Sp, Ten_Sp, Mota_Sp, Mausac_Sp, Slton_Sp, Dvt_Sp, Giaban_Sp, 
                              TrangThai, Ma_Ncc, Ma_Dm, TinhTrangKD
                       FROM SanPham 
                       WHERE Ma_Sp = @MaSP";

                SqlParameter[] pr = { new SqlParameter("@MaSP", maSP) };
                DataTable dt = kn.LayDuLieu(sql, pr);

                if (dt.Rows.Count == 0) return;
                DataRow r = dt.Rows[0];
                txtMaSP.Text = r["Ma_Sp"].ToString();
                txtTenSP.Text = r["Ten_Sp"].ToString();
                txtMoTaSP.Text = r["Mota_Sp"] == DBNull.Value ? "" : r["Mota_Sp"].ToString();
                txtMauSacSP.Text = r["Mausac_Sp"].ToString();
                txtSLSP.Text = r["Slton_Sp"].ToString();
                txtDVTSP.Text = r["Dvt_Sp"].ToString();
                txtGiaBanSP.Text = Convert.ToDecimal(r["Giaban_Sp"]).ToString("N0");

                cboDMSP.SelectedValue = r["Ma_Dm"].ToString();
                cboNCCSP.SelectedValue = r["Ma_Ncc"].ToString();
                chkDangKD.Checked = r["TinhTrangKD"] != DBNull.Value && Convert.ToBoolean(r["TinhTrangKD"]);
            }
            finally
            {
                dangLoadSP = false;
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            ClearFormSP();
            HienThiDanhSachSP();
            txtTKMaSP.Clear();
            txtTKTenSP.Clear();
            cboTKDMSP.SelectedIndex = -1;
            cboTinhTrangSP.SelectedIndex = -1;

            DataTable dt = kn.LayDuLieu("SELECT Ma_Sp, Ten_Sp FROM SanPham");
            AutoCompleteStringCollection maList = new AutoCompleteStringCollection();
            AutoCompleteStringCollection tenList = new AutoCompleteStringCollection();
            foreach (DataRow r in dt.Rows)
            {
                maList.Add(r["Ma_Sp"].ToString());
                tenList.Add(r["Ten_Sp"].ToString());
            }
            txtTKMaSP.AutoCompleteCustomSource = maList;
            txtTKTenSP.AutoCompleteCustomSource = tenList;
        }
    }
}